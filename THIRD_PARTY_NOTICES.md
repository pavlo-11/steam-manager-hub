# Third-party notices

SMH (Steam Manager Hub) is an independent project. It is not affiliated with Valve, Steam, Rick Gibbed, JustArchiNET, or Microsoft.

| Component | Use in SMH | License and notice |
| --- | --- | --- |
| [Steam Achievement Manager](https://github.com/gibbed/SteamAchievementManager) by Rick Gibbed | `SAM.API.dll` provides Steam achievement API access. SMH is a separate application. | [zlib license](licenses/SAM.API-LICENSE.txt) |
| [ArchiSteamFarm](https://github.com/JustArchiNET/ArchiSteamFarm/releases/tag/7.0.0.12) V7.0.0.12 by JustArchiNET | Separate bundled card farming process controlled through its IPC API. | [Apache 2.0 license](ASF/LICENSE.txt); [ASF dependency licenses and notices](licenses/ASF/) |
| [ASF-ui](https://github.com/JustArchiNET/ASF-ui) | Official web assets in `ASF/www/`. | [Apache 2.0 license](licenses/ASF-ui-LICENSE.txt); [web bundle attribution](ASF/www/scripts/main.519d66c.bundle.js.LICENSE.txt) |
| [SteamKit2](https://github.com/SteamRE/SteamKit) 4.0.0-Beta.2 | Dependency of the separate ASF process; SMH does not add another SteamKit2 connection. | [LGPL 2.1 or later notice](licenses/ASF/SteamKit2/license.txt), [full LGPL 2.1 text](licenses/ASF/SteamKit2/LGPL-2.1.txt), and [corresponding source](https://github.com/SteamRE/SteamKit/tree/082594a0d52fb8b3db112a5ed2e1587b85bab963) |
| [.NET runtime components bundled with ASF](https://github.com/dotnet/runtime) | Runtime files included with the standalone ASF distribution. | [Runtime licenses and notices](licenses/ASF/) |
| [Microsoft WebView2 SDK](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.2903.40) 1.0.2903.40 | WebView2 managed assemblies and x86 loader. | [BSD-3-Clause license](licenses/WebView2-LICENSE.txt) and [third-party notice](licenses/WebView2-NOTICE.txt) |

The Apache 2.0 license in the repository root applies to original SMH code. Each component above retains its own license and attribution. The `licenses/ASF/` directory includes the dependency inventory from the bundled ASF distribution. ASF and the original Steam Achievement Manager are credited as independent projects; neither endorses SMH.
