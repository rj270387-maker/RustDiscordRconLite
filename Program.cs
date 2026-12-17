using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Discord;
using Discord.WebSocket;

namespace RustDiscordRconBot;

public partial class Program
{
    private static BotConfig _config = new();
    private static RustWebRconClient _rcon = null!;
    private static DiscordSocketClient _client = null!;
    private static bool _wasConnected = false;

    public static async Task Main()
    {
        string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(configPath))
        {
            Console.WriteLine("appsettings.json not found! / Файл appsettings.json не найден!");
            return;
        }

        var json = await File.ReadAllTextAsync(configPath);
        _config = JsonSerializer.Deserialize<BotConfig>(json) ?? new BotConfig();
        bool en = _config.IsEn;

        if (string.IsNullOrWhiteSpace(_config.DiscordBotToken) || _config.DiscordBotToken.Contains("PUT_YOUR") || _config.DiscordBotToken.Contains("ВСТАВЬТЕ"))
        {
            Console.WriteLine(en ? "Set DiscordBotToken in appsettings.json and restart." : "Укажите DiscordBotToken в appsettings.json и перезапустите бота.");
            return;
        }

        _rcon = new RustWebRconClient(_config);
        _client = new DiscordSocketClient(new DiscordSocketConfig { GatewayIntents = GatewayIntents.Guilds, UseInteractionSnowflakeDate = false });

        _client.Log += LogAsync;
        _client.Ready += ClientReadyAsync;
        _client.SlashCommandExecuted += SlashCommandHandlerAsync;

        using var cts = new CancellationTokenSource();
        _ = Task.Run(() => WatchdogLoopAsync(cts.Token), cts.Token);

        await _client.LoginAsync(TokenType.Bot, _config.DiscordBotToken);
        await _client.StartAsync();

        Console.WriteLine(en ? "Discord RCON Lite is running... Press Ctrl+C to exit." : "Запуск Discord RCON Lite... Нажмите Ctrl+C для выхода.");
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
        try { await Task.Delay(Timeout.Infinite, cts.Token); } catch (TaskCanceledException) { }

        cts.Cancel();
        await _client.StopAsync();
    }

    private static Task LogAsync(LogMessage log)
    {
        Console.WriteLine($"[Discord] {log.Message}");
        return Task.CompletedTask;
    }

    private static async Task ClientReadyAsync()
    {
        bool en = _config.IsEn;
        Console.WriteLine(en ? $"Bot {_client.CurrentUser.Username} (Lite) connected to Discord!" : $"Бот {_client.CurrentUser.Username} (Lite) подключен к Discord!");

        var commands = new List<SlashCommandProperties>
        {
            new SlashCommandBuilder().WithName("status").WithDescription(en ? "Show server status and online players" : "Показать статус сервера и игроков онлайн").Build(),
            new SlashCommandBuilder().WithName("fps").WithDescription(en ? "Show current server FPS" : "Показать текущий FPS сервера").Build()
        };

        try
        {
            if (_config.GuildId != 0)
            {
                var guild = _client.GetGuild(_config.GuildId);
                if (guild != null)
                {
                    await guild.BulkOverwriteApplicationCommandAsync(commands.ToArray());
                    Console.WriteLine(en ? $"Lite slash commands registered for {guild.Name}." : $"Lite Slash-команды зарегистрированы для сервера {guild.Name}.");
                }
            }
            else
            {
                await _client.BulkOverwriteGlobalApplicationCommandsAsync(commands.ToArray());
                Console.WriteLine(en ? "Global Lite slash commands registered." : "Глобальные Lite Slash-команды зарегистрированы.");
            }
        }
        catch (Exception ex) { Console.WriteLine($"[Command Error] {ex.Message}"); }
    }

    private static bool HasPermission(SocketUser user)
    {
        if (_config.AllowedUserIds != null && _config.AllowedUserIds.Contains(user.Id)) return true;
        if (user is SocketGuildUser guildUser)
        {
            if (guildUser.Guild?.OwnerId == user.Id) return true;
            if (guildUser.GuildPermissions.Administrator) return true;
            if (_config.AllowedRoleIds != null && guildUser.Roles != null && guildUser.Roles.Any(r => _config.AllowedRoleIds.Contains(r.Id))) return true;
        }
        return false;
    }
}
