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
        private readonly bool english;
        private readonly CancellationTokenSource lifetime = new CancellationTokenSource();
        private readonly CheckBox enabled = new CheckBox { Content = "Использовать ASF IPC" };
        private readonly CheckBox forget = new CheckBox { Content = "Удалить сохранённый пароль IPC" };
        private readonly TextBox address = new TextBox();
        private readonly PasswordBox password = new PasswordBox();
        private readonly ComboBox accounts = new ComboBox();
        private readonly TextBox bot = new TextBox();
        private readonly TextBlock status = new TextBlock { TextWrapping = TextWrapping.Wrap };
        private AsfIntegration.Settings settings;

        internal AsfSettingsDialog(AsfIntegration service, ulong currentAccount, bool english)
        {
            this.service = service;
            this.english = english;
            enabled.Content = T("Использовать ASF IPC", "Use ASF IPC");
            forget.Content = T("Удалить сохранённый пароль IPC", "Forget saved IPC password");
            Title = "SMH • ASF IPC";
            Width = 480;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var panel = new StackPanel { Margin = new Thickness(18) };
            Content = panel;
            panel.Children.Add(enabled);
            AddField(panel, T("Локальный адрес IPC", "Local IPC address"), address);
            AddField(panel, T("Новый пароль IPC (пусто — оставить прежний)", "New IPC password (leave empty to keep current)"), password);
            panel.Children.Add(forget);
            AddField(panel, T("Аккаунт SMH (Steam ID)", "SMH account (Steam ID)"), accounts);
            AddField(panel, T("Имя одного бота ASF", "ASF bot name"), bot);
            panel.Children.Add(new TextBlock
            {
                Text = T("Имя бота задаётся вручную. Применяйте привязку только после проверки аккаунта в ASF.",
                    "Enter the bot name manually. Verify the account in ASF before binding it."),
                TextWrapping = TextWrapping.Wrap
            });
            var buttons = new WrapPanel();
            panel.Children.Add(buttons);
            var save = new Button { Content = T("Сохранить", "Save") };
            var remove = new Button { Content = T("Удалить привязку", "Remove binding") };
            var check = new Button { Content = T("Проверить бота", "Check bot") };
            var recover = new Button { Content = T("Сверить журнал", "Reconcile journal") };
            buttons.Children.Add(save);
            buttons.Children.Add(remove);
            buttons.Children.Add(check);
            buttons.Children.Add(recover);
            panel.Children.Add(status);

            Closed += (_, __) => { lifetime.Cancel(); password.Clear(); lifetime.Dispose(); };
            try { settings = service.Load(); }
            catch { status.Text = T("Не удалось прочитать настройки ASF.", "Could not read ASF settings."); return; }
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
                if (MessageBox.Show(this, T("Подтвердите, что вы проверили результат прерванной операции Steam. SMH сверит сохранённую привязку и журнал с отключённым ботом. Команды ASF отправлены не будут.",
                        "Confirm that you reviewed the interrupted Steam operation. SMH will reconcile the binding and journal while the bot is disconnected. No ASF commands will be sent."),
                        T("Сверка журнала ASF", "ASF journal reconciliation"), MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
                recover.IsEnabled = false;
                var token = lifetime.Token;
                try
                {
                    var result = await service.ReconcileAsync(key, token);
                    status.Text = result == Sam.SteamActivity.ActivityResult.Completed
                        ? T("Сверка прошла. Можно повторить операцию.", "Reconciliation completed. You can retry the operation.")
                        : T("Доступ заблокирован: ", "Access blocked: ") + result + T(". Проверьте сохранённую привязку, журнал и состояние бота.", ". Check the binding, journal, and bot state.");
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { }
                catch { status.Text = T("Не удалось сверить журнал. Доступ остаётся заблокирован.", "Could not reconcile the journal. Access remains blocked."); }
                finally { recover.IsEnabled = true; }
            };
            check.Click += async (_, __) =>
            {
                check.IsEnabled = false;
                var token = lifetime.Token;
                try
                {
                    var candidate = Candidate(false);
                    if (english)
                    {
                        var observed = await service.ObserveAsync(candidate, accounts.SelectedItem as string ?? "", token);
                        status.Text = "IPC: " + observed.Ipc.Replace(" · пароль IPC не принят", " · IPC password rejected")
                            .Replace(" · Нет привязки бота", " · No bot binding") +
                            " | Steam: " + (observed.Bot?.SteamConnection.ToString() ?? "Unknown") +
                            " | Farm: " + (observed.Bot?.Farm.ToString() ?? "Unknown") +
                            " | Transition: " + (observed.Handoff ?? "Unknown");
                    }
                    else status.Text = await service.CheckAsync(candidate, accounts.SelectedItem as string ?? "", token);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { }
                catch { status.Text = T("Не удалось проверить IPC. Проверьте адрес, пароль и имя бота.", "Could not check IPC. Check the address, password, and bot name."); }
                finally { check.IsEnabled = true; }
            };
        }

        private string T(string russian, string englishText) => english ? englishText : russian;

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
                status.Text = T("Настройки сохранены.", "Settings saved.");
            }
            catch (InvalidOperationException) { status.Text = T("Этот бот уже привязан к другому аккаунту.", "This bot is already bound to another account."); }
            catch (System.IO.IOException) { status.Text = T("Настройки заняты или изменились. Дождитесь окончания операции и откройте настройки снова.", "Settings are busy or changed. Wait for the operation to finish, then reopen settings."); }
            catch { status.Text = T("Не удалось сохранить настройки. Проверьте адрес, имя бота и настройки пароля.", "Could not save settings. Check the address, bot name, and password options."); }
        }
    }
}
