using System;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Discord;
using Discord.WebSocket;

namespace RustDiscordRconBot;

public partial class Program
{
    private static Embed BuildCommandResultEmbed(string command, string response, SocketUser user)
    {
        bool en = _config.IsEn;
        if (string.IsNullOrWhiteSpace(response))
            response = en ? "Command executed successfully (empty response)." : "Команда успешно выполнена (пустой ответ сервера).";
        if (response.Length > 3800)
            response = response.Substring(0, 3800) + (en ? "\n... [truncated]" : "\n... [вывод обрезан]");

        bool isError = response.StartsWith("Сервер Rust не отвечает") || response.StartsWith("Таймаут")
            || response.StartsWith("Rust server is not responding") || response.StartsWith("Server response timeout");
        string fence = new string((char)96, 3);

        return new EmbedBuilder()
            .WithAuthor(user.Username, user.GetAvatarUrl() ?? user.GetDefaultAvatarUrl())
            .WithTitle(isError ? (en ? "⚠️ RCON Execution Error" : "⚠️ Ошибка выполнения RCON") : (en ? "✅ Rust Server Response" : "✅ Ответ сервера Rust"))
            .AddField(en ? "Executed Command" : "Выполненная команда", $"`{command}`", inline: false)
            .WithDescription($"{fence}\n{response}\n{fence}")
            .WithColor(isError ? new Color(230, 126, 34) : new Color(52, 152, 219))
            .WithFooter(en
                ? "Rust RCON Lite • Full control panel, moderation & Linux build: https://boosty.to"
                : "Rust RCON Lite • Полная панель управления, модерация и Linux-сборка: https://boosty.to")
            .WithCurrentTimestamp()
            .Build();
    }

    private static async Task WatchdogLoopAsync(CancellationToken ct)
    {
        bool en = _config.IsEn;
        while (!ct.IsCancellationRequested)
        {
            if (!_rcon.IsConnected)
            {
                if (_wasConnected)
                {
                    _wasConnected = false;
                    await _client.SetGameAsync(en ? "🔴 Server Offline" : "🔴 Сервер оффлайн");
                    await SendAlertEmbedAsync(
                        en ? "🚨 ALERT! Rust Server Unreachable" : "🚨 ТРЕВОГА! Сервер Rust недоступен",
                        en ? "WebRCON connection lost. The server may have crashed or restarted." : "Соединение по WebRCON разорвано. Возможен краш или перезагрузка.",
                        new Color(231, 76, 60));
                }
                try
                {
                    await _rcon.ConnectAsync(ct);
                    if (_rcon.IsConnected)
                    {
                        _wasConnected = true;
                        Console.WriteLine(en ? "[WebRCON] Connected to Rust server." : "[WebRCON] Подключено к серверу Rust.");
                        await SendAlertEmbedAsync(
                            en ? "✅ Rust Server is Back Online!" : "✅ Сервер Rust снова в сети!",
                            en ? "WebRCON connection has been restored." : "Соединение по WebRCON успешно восстановлено.",
                            new Color(46, 204, 113));
                    }
                }
                catch { }
            }
            else
            {
                try
                {
                    string statusRaw = await _rcon.SendCommandAsync("status", 2000);
                    string fpsRaw = await _rcon.SendCommandAsync("fps", 2000);
                    var pMatch = Regex.Match(statusRaw, @"players\s*:\s*(\d+)\s*\((\d+)\s*max\)");
                    var fMatch = Regex.Match(fpsRaw, @"(\d+)");

                    if (pMatch.Success)
                    {
                        string fpsText = fMatch.Success ? $" • {fMatch.Groups[1].Value} FPS" : "";
                        string prefix = en ? "Online" : "Онлайн";
                        await _client.SetGameAsync($"{prefix}: {pMatch.Groups[1].Value}/{pMatch.Groups[2].Value}{fpsText}");
                    }
                }
                catch { }
            }
            await Task.Delay(30000, ct);
        }
    }

    private static async Task SendAlertEmbedAsync(string title, string description, Color color)
    {
        if (_config.AlertChannelId == 0) return;
        try
        {
            if (_client.GetChannel(_config.AlertChannelId) is IMessageChannel channel)
            {
                var embed = new EmbedBuilder()
                    .WithTitle(title)
                    .WithDescription(description)
                    .WithColor(color)
                    .WithFooter("Rust Watchdog Monitor • https://boosty.to")
                    .WithCurrentTimestamp()
                    .Build();
                await channel.SendMessageAsync(embed: embed);
            }
        }
        catch (Exception ex) { Console.WriteLine($"[Alert Error] {ex.Message}"); }
    }
}
