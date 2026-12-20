# Сторонние компоненты SAM v1.0.0-beta.4

| Компонент | Версия и условия |
|---|---|
| Steam Achievement Manager API | Оригинальный `SAM.API.dll` Rick Gibbed из [релиза 7.0.41](https://github.com/gibbed/SteamAchievementManager/releases/tag/7.0.41), zlib. Лицензия в [Licenses/SAM.API-LICENSE.txt](Licenses/SAM.API-LICENSE.txt). [Исходники SAM API](https://github.com/gibbed/SteamAchievementManager/tree/7.0.41/SAM.API). SAM Gaming Hub — отдельный интерфейс. |
| ArchiSteamFarm | Неизменённый исполняемый файл [ASF 7.0.0.12 win-x64](https://github.com/JustArchiNET/ArchiSteamFarm/releases/tag/7.0.0.12), © JustArchiNET, Apache-2.0. [Лицензия ASF](ASF/LICENSE.txt) и [исходники](https://github.com/JustArchiNET/ArchiSteamFarm/tree/8591054ad16ce2c492321158a9e756c3773a37c7). |
| ASF-ui | Веб-ресурсы официального архива ASF, исходный [коммит cc6521a](https://github.com/JustArchiNET/ASF-ui/tree/cc6521a3ac49ec35398824c56d10c69f3c5758b1). [Лицензия ASF-ui](Licenses/ASF-ui-LICENSE.txt). Уведомления библиотек веб-пакета сохранены в `ASF/www/scripts`. |
| Microsoft Edge WebView2 SDK | [NuGet 1.0.2903.40](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.2903.40). [Лицензия](Licenses/WebView2-LICENSE.txt) и [уведомление](Licenses/WebView2-NOTICE.txt) из пакета Microsoft. WebView2 Runtime устанавливается отдельно по условиям Microsoft. |
| SteamKit2 | [4.0.0-Beta.2](https://www.nuget.org/packages/SteamKit2/4.0.0-Beta.2), LGPL 2.1, входит в самостоятельный ASF. [Лицензия SteamKit2](Licenses/ASF/SteamKit2/license.txt), [исходники](https://github.com/SteamRE/SteamKit/tree/082594a0d52fb8b3db112a5ed2e1587b85bab963). В SAM библиотека SteamKit2 отдельно не загружается. |
| .NET и ASP.NET Core | 11.0.1 в составе самостоятельного ASF. Лицензии, уведомления и перечень пакетов ASF находятся в `Licenses/ASF`. .NET Framework для SAM устанавливается отдельно. |

Архив `SAM-v1.0.0-beta.4-third-party-source.zip` поставляется рядом с основным ZIP и содержит соответствующие версии ASF, ASF-ui, SteamKit2 и его подмодуля, а также инструкцию сборки ASF со своей версией SteamKit2. Для отладки изменений SteamKit2 применяются разрешения LGPL 2.1, включая возможность модификации и обратной разработки для отладки таких изменений.

Наименования сторонних проектов и их уведомления приведены для указания происхождения компонентов. Valve, Microsoft, Gibbed и разработчики ASF не выступают организаторами этой беты.


