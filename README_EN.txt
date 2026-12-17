Rust Discord RCON Monitor (Lite) v1.0
======================================

Requirements:
- Windows x64
- .NET 10.0 Runtime (x64): https://microsoft.com/en-us/download/dotnet/10.0
- Rust server running with +rcon.web 1

Setup:
1. Create a bot in Discord Developer Portal (https://discord.com/developers/applications) and copy the Bot Token.
2. Invite the bot to your server with "bot" and "applications.commands" scopes.
3. Open appsettings.json and fill in:
   - DiscordBotToken: your Discord bot token
   - GuildId: your Discord server ID (for instant slash command registration, or leave 0 for global)
   - AlertChannelId: channel ID for server offline/online Watchdog alerts (or 0 to disable)
   - AllowedUserIds / AllowedRoleIds: Discord IDs allowed to use /status and /fps (server Admins have access by default)
   - RconHost, RconPort, RconPassword: your Rust WebRCON credentials
4. Run RustDiscordRconBot.exe.

Need full control panel (/server), /kick_player, /ban_player, /say, /restart, /cmd, audit logs, and native Linux x64 build?
Check out the Full Pro Version: https://boosty.to/rjohndev?utm_source=nexusmods&utm_medium=readme&utm_campaign=rust_rcon_lite
