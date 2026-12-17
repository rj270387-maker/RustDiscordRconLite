# Rust Discord RCON Monitor (Lite)

A lightweight standalone Discord RCON bot for Rust servers built with C# (.NET 10 + Discord.Net). Connects directly via WebRCON (+rcon.web 1) without needing Oxide or Carbon plugins.

### Features
- **Live Discord Activity:** Automatically updates bot status every 30 seconds with player count and server FPS (Online: 45/100 • 240 FPS).
- **Watchdog Monitor:** Sends instant Embed alerts to your Discord channel when the Rust server goes offline, crashes, or comes back online.
- **Slash Commands:** Check server details and performance via /status and /fps (private ephemeral replies).
- **Access Control:** Restrict commands by Discord User IDs, Role IDs, or Administrator permissions.
- **Bilingual UI:** Supports English ("en") and Russian ("ru") in ppsettings.json.

### Requirements
- Windows x64
- [.NET 10.0 Runtime](https://microsoft.com/en-us/download/dotnet/10.0) (x64)
- Rust server running with +rcon.web 1

### Full Pro Version
Looking for the interactive /server control panel, /kick_player, /ban_player, /say, /restart, /cmd, admin audit logs, and a native **Linux x64** build?
Get the Full Pro Version on [Boosty](https://boosty.to/rjohn_dev?utm_source=github&utm_medium=readme&utm_campaign=rust_rcon_lite).
