# ASF session-recovery delay experiment

The bundled ASF managed by SAM uses `MinFarmingDelayAfterBlock = 5`. SAM applies this once to the bundled ASF global configuration, preserving all other existing settings. It does not write to external ASF installations.

The fragments are references for changing only that property in an existing ASF global config. They are not complete ASF configuration files. If repeated Steam-session conflicts occur, open `config/ASF.json` in the data folder used by the bundled ASF, change only `MinFarmingDelayAfterBlock` to `60` (the value shown in `ASF-global-delay-60-restore.fragment.json`), save, and restart bundled ASF normally. SAM will preserve that manual value after its one-time default initialization.

Do not copy either fragment over the full `ASF.json` file. SAM's Steam-session release checks and confirmation flow remain required.
