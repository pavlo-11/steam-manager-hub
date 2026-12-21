<div align="center">
  <img src="docs/assets/smh-logo.svg" width="96" height="96" alt="SMH logo">

  # SMH — Steam Manager Hub

  **Your Steam library, achievements, card farming, and playtime in one desktop hub.**

  A Windows app that brings everyday Steam account tools into one clear interface.

  [**Download for Windows (.zip — includes SMH.exe)**](https://github.com/NemoiBread/steam-manager-hub/releases/download/v1.0.0-beta.9/SMH-v1.0.0-beta.9-win-x86.zip) · [See screenshots](#screenshots) · [Read the security notes](#security-and-privacy)
</div>

> [!IMPORTANT]
> SMH is an independent community project. It is not affiliated with or endorsed by Valve, [Steam Achievement Manager](https://github.com/gibbed/SteamAchievementManager), or [ArchiSteamFarm](https://github.com/JustArchiNET/ArchiSteamFarm). Use account automation with awareness of Steam's and each game's rules.

<div align="center">
  <img src="docs/assets/feature-tour.gif" alt="Short tour of the SMH library, plan chains, and playtime screens" width="900">
  <br><sub>Quick UI tour · real application captures · no Steam operation is started</sub>
</div>

## Why use SMH?

| In SMH | What it does |
| --- | --- |
| **Game library** | Browse, search, filter, and open games from a visual library. |
| **Achievements** | Manage one game's achievements or run selected bulk operations with backups and progress reporting. |
| **Plan Chains** | Save JSON achievement plans and run them in sequence across games. |
| **Playtime** | Queue game sessions, set duration goals, and monitor progress. |
| **Card farming** | Set up and control the bundled, separately running ArchiSteamFarm (ASF) process from the Card Farming tab. |
| **Activity coordination** | Coordinate conflicting SAM and ASF work on the same account instead of running both activities at once. |

### SMH and the original SAM

SMH builds on the Steam achievement API from the [original Steam Achievement Manager](https://github.com/gibbed/SteamAchievementManager); it is a separate application with a broader workflow.

| Capability | Original SAM | SMH |
| --- | :---: | :---: |
| View and edit achievements for one game | ✓ | ✓ |
| Bulk achievement processing and reports | — | ✓ |
| Saved achievement plans and multi-game chains | — | ✓ |
| Dedicated playtime queue and session goals | — | ✓ |
| Card farming through ASF IPC | — | ✓ |

## Screenshots

These are captures of the English SMH interface. The personal profile sidebar and account status footer have been cropped for privacy. Empty queues show the initial state; no farming or achievement operation was run for these captures.

| Game library | Plan Chains |
| --- | --- |
| ![SMH game library](docs/assets/library.png) | ![SMH Plan Chains](docs/assets/chains.png) |

<details>
<summary>Playtime screen</summary>

![SMH Playtime](docs/assets/playtime.png)

</details>

## Download and first run

The executable is inside the release ZIP, because SMH needs its WebView files, libraries, and ASF folder beside it. GitHub's **Source code** links are source archives, not ready-to-run builds.

1. Download **[SMH-v1.0.0-beta.9-win-x86.zip](https://github.com/NemoiBread/steam-manager-hub/releases/download/v1.0.0-beta.9/SMH-v1.0.0-beta.9-win-x86.zip)** from [Releases](https://github.com/NemoiBread/steam-manager-hub/releases).
2. Extract the **whole** archive to a writable folder.
3. Open the extracted folder and run **`SMH.exe`**. Keep `WebUI/`, `ASF/`, and the DLLs beside it.
4. Install the [.NET Framework 4.8 Runtime](https://dotnet.microsoft.com/download/dotnet-framework/net48) and [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) if Windows asks for them.
5. Start the Steam client to use the library and achievement features. Choose **Card Farming** to follow the guided ASF setup for your own Steam account.

SMH is built for Windows x86; its bundled ASF component is a separate Windows x64 process. Card farming needs a 64-bit Windows installation. Do not run `SMH.exe` directly from inside the ZIP.

## Card farming in brief

Open **Card Farming**. The tab guides you through ASF setup, bot creation and sign-in, Steam Guard prompts, and starting or pausing farming. ASF runs as a separate process from the `ASF/` folder and SMH controls it through ASF's local IPC API. If SMH asks to switch between farming and an achievement or playtime task, review the prompt before proceeding.

ASF and Steam may require you to approve sign-in in your authenticator. Never share your Steam password, Steam Guard code, or IPC password with anyone. See the [ASF project](https://github.com/JustArchiNET/ArchiSteamFarm) for its own documentation and support.

## Security and privacy

- The source is open for inspection. SMH restricts ASF IPC to loopback addresses. The IPC password saved in SMH settings is encrypted for the current Windows user with DPAPI; ASF also keeps its own IPC password in the local `ASF/config/ASF.json` file.
- During bot creation, SMH sends the Steam password to ASF's local encryption endpoint and stores the ASF-encrypted result in `ASF/config/<bot>.json`. The Steam login name is stored there in readable text. Steam Guard input is submitted to ASF over local IPC. SMH does not ship with an account or credentials.
- Treat the whole `ASF/config/` directory as sensitive. Keep it out of shared or cloud-synced folders and do not upload it, even though Git and the official release archive exclude it.
- Release archives exclude local ASF bot configuration, logs, caches, and SMH account data. Check your archive before redistributing a modified build.
- Do not post raw logs or configuration files publicly: they may contain account identifiers or other sensitive information. Redact them before opening an issue.
- Achievement and farming automation can be subject to Steam, game-specific, and third-party service rules. SMH cannot promise that an account will be free of restrictions.

For reporting a security issue, see [SECURITY.md](SECURITY.md).

## Build from source

The main WPF application is in the repository root; its explicit compile list is in `SMH.csproj`. `tools/` contains the separate Steam activity core, the playtime worker, and isolated probes/tests. `ASF/` is the separately licensed runtime SMH uses for card farming. See the [project map](docs/PROJECT_STRUCTURE.md) before opening a subproject.

Open `SMH.csproj` in Visual Studio with the .NET Framework 4.8 Developer Pack, or run:

```powershell
msbuild SMH.csproj /t:Build /p:Configuration=Release /p:Platform=x86
```

The output is `bin/x86/Release/net48/SMH.exe`. The project includes `SAM.API.dll`, WebView2 SDK assemblies, and the standalone ASF distribution under their own licenses. The `ASF/config/`, `ASF/logs/`, and `ASF/cache/` directories are excluded from source control.

## License and credits

Original SMH code is licensed under [Apache License 2.0](LICENSE). See [NOTICE](NOTICE) and [third-party notices](THIRD_PARTY_NOTICES.md) for SAM.API, ASF, the ASF web interface, and WebView2 attribution. Steam and related marks belong to their respective owners.
