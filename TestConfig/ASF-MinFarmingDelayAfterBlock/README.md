# ASF session-recovery delay experiment

These are small JSON fragments for ASF's global `ASF.json`. They are not complete ASF configuration files.

1. Back up the existing `ASF/config/ASF.json` outside the ASF config directory.
2. In the existing file, change only `MinFarmingDelayAfterBlock` to `15` using `ASF-global-delay-15.fragment.json` as the value reference. Preserve every other setting and credential.
3. Restart ASF through its normal shutdown and startup flow, then test SAM ↔ ASF switching.
4. To revert, change the same property to `60` using `ASF-global-delay-60-restore.fragment.json`, then restart ASF normally.

This changes only ASF's post-`LoggedInElsewhere` farming cooldown. SAM's Steam-session release checks and confirmation flow remain required. Do not copy either fragment over the full `ASF.json` file.
