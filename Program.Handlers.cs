using System;
using System.Threading.Tasks;
using Discord.WebSocket;

namespace RustDiscordRconBot;

public partial class Program
{
    private static async Task SlashCommandHandlerAsync(SocketSlashCommand command)
    {
        try
        {
            await command.DeferAsync(ephemeral: true);

            if (!HasPermission(command.User))
            {
                string denied = _config.IsEn
                    ? $"⛔ Access denied. Your Discord ID: `{command.User.Id}`"
                    : $"⛔ Доступ запрещён. Ваш Discord ID: `{command.User.Id}`";
                await command.FollowupAsync(denied, ephemeral: true);
                return;
            }

            string rconCmd = command.Data.Name switch
            {
                "status" => "status",
                "fps" => "fps",
                _ => ""
            };

            if (string.IsNullOrWhiteSpace(rconCmd))
            {
                await command.FollowupAsync(_config.IsEn ? "⚠️ Unknown command." : "⚠️ Неизвестная команда.", ephemeral: true);
                return;
            }

            string reply = await _rcon.SendCommandAsync(rconCmd);
            await command.FollowupAsync(embed: BuildCommandResultEmbed(rconCmd, reply, command.User), ephemeral: true);
        }
        catch (Exception ex) { Console.WriteLine($"[Slash Error] {ex}"); }
    }
}
