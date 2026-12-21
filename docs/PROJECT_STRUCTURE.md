# Project map

SMH is a .NET Framework 4.8 WPF desktop app with a WebView2 interface. The solution uses a small number of top-level folders; this page explains which ones users and contributors need.

```text
.
├── App.xaml, MainWindow.xaml, *.cs   Main WPF application and Steam integration
├── SMH.csproj                        Main app build definition
├── WebUI/                            HTML, CSS, and JavaScript interface
├── tools/
│   ├── SteamActivity.Core/           Account activity coordination library
│   ├── SAM.GameTime.Worker/          Separate playtime worker process
│   ├── SteamActivity.Core.Tests/     Coordinator and SAM integration tests
│   ├── AsfIpcProbe*/                 Standalone ASF IPC diagnostics and tests
│   └── SAMMultiAppIdContextProbe/    Isolated SAM API investigation
├── ASF/                              Bundled standalone ASF runtime and plugins
├── vendor/                           App library assemblies
├── licenses/                         ASF and dependency license inventory
├── docs/assets/                      README screenshots, logo, and GIF
└── Releases/SMH/                     Published beta archive, checksum, and notes
```

## Start here

- **Running the app:** download a ZIP from [GitHub Releases](https://github.com/NemoiBread/steam-manager-hub/releases), extract the whole archive, and run `SMH.exe`.
- **Building the app:** open `SMH.csproj` or run the MSBuild command in the root [README](../README.md).
- **Changing UI text or layout:** edit `WebUI/app.js`, `WebUI/index.html`, and `WebUI/style.css`.
- **Changing ASF integration:** start with `AsfIntegration.cs`; ASF is a separate process and its own licenses are in `licenses/ASF/`.
- **Understanding the playtime worker:** start with `GameTimeExperience.cs` and `tools/SAM.GameTime.Worker/`.
- **Running tests or probes:** inspect the README or project file in the specific `tools/` subfolder. Probe projects are diagnostics and are not launched by the main app.

## Why ASF is in the repository

`ASF/` is required at runtime for the Card Farming tab. It is an upstream third-party Windows x64 distribution, not SMH application source. Its configuration, logs, and cache are user-generated and excluded from Git and release archives.

## Areas to keep separate

The standalone IPC probes and the `SAMMultiAppIdContextProbe` are investigation tools. They are useful for maintainers but are not part of the end-user workflow. The production app builds from `SMH.csproj` and references only the relevant core and worker projects.
