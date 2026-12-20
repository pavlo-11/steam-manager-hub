using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace SamModernScheduler1111
{
    internal sealed class AsfSettingsDialog : Window
    {
        private readonly AsfIntegration service;
        private readonly CancellationTokenSource lifetime = new CancellationTokenSource();
        private readonly CheckBox enabled = new CheckBox { Content = "Использовать ASF IPC" };
        private readonly CheckBox forget = new CheckBox { Content = "Удалить сохранённый пароль IPC" };
        private readonly TextBox address = new TextBox();
        private readonly PasswordBox password = new PasswordBox();
        private readonly ComboBox accounts = new ComboBox();
        private readonly TextBox bot = new TextBox();
        private readonly TextBlock status = new TextBlock { TextWrapping = TextWrapping.Wrap };
        private AsfIntegration.Settings settings;

        internal AsfSettingsDialog(AsfIntegration service, ulong currentAccount)
        {
            this.service = service;
            Title = "SAM • ASF IPC";
            Width = 480;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var panel = new StackPanel { Margin = new Thickness(18) };
            Content = panel;
            panel.Children.Add(enabled);
            AddField(panel, "Локальный адрес IPC", address);
            AddField(panel, "Новый пароль IPC (пусто — оставить прежний)", password);
            panel.Children.Add(forget);
            AddField(panel, "Аккаунт SAM (Steam ID)", accounts);
            AddField(panel, "Имя одного бота ASF", bot);
            panel.Children.Add(new TextBlock
            {
                Text = "Имя бота задаётся вручную. Применяйте привязку только после проверки аккаунта в ASF.",
                TextWrapping = TextWrapping.Wrap
            });
            var buttons = new WrapPanel();
            panel.Children.Add(buttons);
            var save = new Button { Content = "Сохранить" };
            var remove = new Button { Content = "Удалить привязку" };
            var check = new Button { Content = "Проверить бота" };
            var recover = new Button { Content = "Сверить журнал" };
            buttons.Children.Add(save);
            buttons.Children.Add(remove);
            buttons.Children.Add(check);
            buttons.Children.Add(recover);
            panel.Children.Add(status);

            Closed += (_, __) => { lifetime.Cancel(); password.Clear(); lifetime.Dispose(); };
            try { settings = service.Load(); }
            catch { status.Text = "Не удалось прочитать настройки ASF."; return; }
            enabled.IsChecked = settings.Enabled;
            address.Text = settings.Address;
            foreach (var key in settings.Bindings.Keys) accounts.Items.Add(key);
            string current = currentAccount == 0 ? null : currentAccount.ToString(CultureInfo.InvariantCulture);
            if (current != null && !accounts.Items.Contains(current)) accounts.Items.Add(current);
            accounts.SelectionChanged += (_, __) =>
            {
                string name;
                string key = accounts.SelectedItem as string;
                bot.Text = key != null && settings.Bindings.TryGetValue(key, out name) ? name : "";
            };
            accounts.SelectedItem = current;
            if (accounts.SelectedIndex < 0 && accounts.Items.Count > 0) accounts.SelectedIndex = 0;
            save.Click += (_, __) => Save(false);
            remove.Click += (_, __) => Save(true);
            recover.Click += async (_, __) =>
            {
                if (!(accounts.SelectedItem is string key)) return;
                if (MessageBox.Show(this, "Подтвердите, что вы проверили результат прерванной операции Steam. SAM сверит сохранённую привязку и журнал с отключённым ботом. Команды ASF отправлены не будут.",
                        "Сверка журнала ASF", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
                recover.IsEnabled = false;
                var token = lifetime.Token;
                try
                {
                    var result = await service.ReconcileAsync(key, token);
                    status.Text = result == Sam.SteamActivity.ActivityResult.Completed
                        ? "Сверка прошла. Можно повторить операцию."
                        : "Доступ заблокирован: " + result + ". Проверьте сохранённую привязку, журнал и состояние бота.";
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { }
                catch { status.Text = "Не удалось сверить журнал. Доступ остаётся заблокирован."; }
                finally { recover.IsEnabled = true; }
            };
            check.Click += async (_, __) =>
            {
                check.IsEnabled = false;
                var token = lifetime.Token;
                try
                {
                    var candidate = Candidate(false);
                    status.Text = await service.CheckAsync(candidate, accounts.SelectedItem as string ?? "", token);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { }
                catch { status.Text = "Не удалось проверить IPC. Проверьте адрес, пароль и имя бота."; }
                finally { check.IsEnabled = true; }
            };
        }

        private static void AddField(Panel panel, string label, Control field)
        {
            panel.Children.Add(new TextBlock { Text = label, Margin = new Thickness(0, 7, 0, 2) });
            panel.Children.Add(field);
        }

        private AsfIntegration.Settings Candidate(bool remove)
        {
            var next = new AsfIntegration.Settings
            {
                Enabled = enabled.IsChecked == true,
                Address = address.Text.Trim(),
                ProtectedPassword = forget.IsChecked == true ? null : settings.ProtectedPassword
            };
            foreach (var item in settings.Bindings) next.Bindings.Add(item.Key, item.Value);
            if (accounts.SelectedItem is string key)
            {
                if (remove) next.Bindings.Remove(key);
                else if (!string.IsNullOrWhiteSpace(bot.Text)) next.Bindings[key] = bot.Text.Trim();
            }
            if (password.Password.Length > 0) next.SetPassword(password.Password);
            next.Registry();
            return next;
        }

        private void Save(bool remove)
        {
            try
            {
                var next = Candidate(remove);
                service.Save(next, settings);
                settings = next;
                if (remove) bot.Clear();
                password.Clear();
                forget.IsChecked = false;
                status.Text = "Настройки сохранены.";
            }
            catch (InvalidOperationException) { status.Text = "Этот бот уже привязан к другому аккаунту."; }
            catch (System.IO.IOException) { status.Text = "Настройки заняты или изменились. Дождитесь окончания операции и откройте настройки снова."; }
            catch { status.Text = "Не удалось сохранить настройки. Проверьте адрес, имя бота и настройки пароля."; }
        }
    }
}
