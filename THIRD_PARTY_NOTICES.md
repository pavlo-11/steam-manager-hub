# Third-party notices

SMH (Steam Manager Hub) is an independent project. It is not affiliated with Valve, Steam, Rick Gibbed, JustArchiNET, or Microsoft.

| Component | Use in SMH | License and notice |
| --- | --- | --- |
| [Steam Achievement Manager](https://github.com/gibbed/SteamAchievementManager) by Rick Gibbed | `SAM.API.dll` provides Steam achievement API access. SMH is a separate application. | [zlib license](licenses/SAM-API-zlib.txt) |
| [ArchiSteamFarm](https://github.com/JustArchiNET/ArchiSteamFarm) V7.0.0.12 by JustArchiNET | Separate bundled card farming process controlled through its IPC API. | [Apache 2.0 license](ASF/LICENSE.txt) |
| [ASF web interface and its bundled dependencies](https://github.com/JustArchiNET/ArchiSteamFarm) | Files under `ASF/www/`. | [Bundled attribution file](ASF/www/scripts/main.519d66c.bundle.js.LICENSE.txt). Retain this file with the ASF distribution. |
| [Microsoft WebView2 SDK](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.2903.40) 1.0.2903.40 | WebView2 managed assemblies and x86 loader. | [BSD-3-Clause license](licenses/WebView2-BSD-3-Clause.txt) |

The Apache 2.0 license in the repository root applies to original SMH code. Each component above retains its own license and attribution. ASF and the original Steam Achievement Manager are credited as independent projects; neither endorses SMH.
