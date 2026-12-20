# SAM source recovery notes

This working tree is based on the unmodified `AsfFinalCheckpoint/source` checkpoint. Beta4 behavior was ported selectively; `RecoveredSource` was used only as a reference.

## Build

- Target: .NET Framework 4.8, x86.
- Build: `dotnet msbuild SamModernScheduler1111.csproj -t:Rebuild -p:Configuration=Release -p:Platform=x86`
- Main output: `bin/x86/Release/net48/SAM.exe`.
- ASF is bundled as a separate x64 process. WebView2 and SAM.API references are in `vendor/`.

## Dependency provenance

- `SAM.API.dll` and WebView2 1.0.2903.40 reference assemblies were copied from the supplied Beta4 distribution.
- `WebView2Loader.dll` is the x86 native loader from the same distribution.
- ASF runtime files under `ASF/` were copied from the supplied Beta4 distribution. Per-user ASF config, logs and cache are ignored by Git.
- `Properties/Resources.resx` is an empty resource table. The original generated `Resources` class contains no resource keys, and the checkpoint omitted the file referenced by its project.

## Restored behavior

- Account-scoped application data keyed by SteamID64 and account checks around library and profile operations.
- Automatic initial library sync after Steam identity and WebUI are ready.
- Steam ownership check and stats-callback-driven schema load.
- Beta4 WebUI assets, first-run ASF IPC setup, launch progress and bot-creation flow.
- Patch 1 reliability changes for chain cancellation, child exit status, queue summaries and `StoreStats()` failures.

The Steam login and achievements flow still needs manual verification against a live Steam account. Automated tests cover the existing Steam Activity/ASF core and IPC probe, not the WPF/WebView2 UI.
