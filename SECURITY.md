# Security policy

SMH interacts with Steam accounts and a local ArchiSteamFarm (ASF) process. Please report suspected credential exposure, unsafe IPC handling, or account-security issues privately before posting a public issue. Use the repository's [GitHub security advisory form](https://github.com/NemoiBread/steam-manager-hub/security/advisories/new) when available, or contact the repository owner privately.

Never include Steam passwords, Steam Guard codes, ASF IPC passwords, bot configuration, `.maFile` files, raw logs, or unredacted account identifiers in a report.

## What SMH stores

SMH protects the saved ASF IPC password in its settings with Windows DPAPI for the current user. ASF also stores the IPC password in readable JSON in `ASF/config/ASF.json`. When you create a bot, SMH sends the Steam password to ASF's local encryption endpoint, then saves the ASF-encrypted result and a readable Steam login name in `ASF/config/<bot>.json`. One-time Steam Guard input is sent to ASF over local IPC. ASF remains a separate process and manages its own bot configuration and Steam sign-in.

Keep `ASF/config/` outside shared and cloud-synced folders. A release archive must not contain `ASF/config/`, `ASF/logs/`, `ASF/cache/`, or user data generated while running the app.

Local IPC is intended for use on the same machine. If you expose ASF IPC to a network, secure it according to ASF's own documentation and understand that this changes your risk.

## Scope and limitations

SMH is independent of Valve, SAM, and ASF. No account automation tool can guarantee that Steam, a game developer, or a third-party service will not restrict an account. Review each platform's rules and use only accounts you control.
