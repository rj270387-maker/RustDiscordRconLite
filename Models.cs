using System.Collections.Generic;

namespace RustDiscordRconBot;

public class BotConfig
{
    public string Language { get; set; } = "ru";
    public string DiscordBotToken { get; set; } = "";
    public ulong GuildId { get; set; } = 0;
    public ulong AlertChannelId { get; set; } = 0;
    public List<ulong> AllowedUserIds { get; set; } = new();
    public List<ulong> AllowedRoleIds { get; set; } = new();
    public string RconHost { get; set; } = "127.0.0.1";
    public int RconPort { get; set; } = 28016;
    public string RconPassword { get; set; } = "";

    public bool IsEn => Language.Trim().Equals("en", System.StringComparison.OrdinalIgnoreCase);
}

public class RconPacket
{
    public int Identifier { get; set; }
    public string Message { get; set; } = "";
    public string Name { get; set; } = "DiscordRconBot";
    public string Type { get; set; } = "Generic";
}
