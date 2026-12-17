using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace RustDiscordRconBot;

public class RustWebRconClient
{
    private readonly BotConfig _config;
    private ClientWebSocket? _ws;
    private int _packetIdCounter = 1000;
    private readonly ConcurrentDictionary<int, TaskCompletionSource<string>> _pendingCommands = new();

    public bool IsConnected => _ws != null && _ws.State == WebSocketState.Open;

    public RustWebRconClient(BotConfig config)
    {
        _config = config;
    }

    public async Task ConnectAsync(CancellationToken ct)
    {
        _ws?.Dispose();
        _ws = new ClientWebSocket();
        var uri = new Uri($"ws://{_config.RconHost}:{_config.RconPort}/{_config.RconPassword}");
        await _ws.ConnectAsync(uri, ct);
        _ = Task.Run(() => ReceiveLoopAsync(ct), ct);
    }

    private async Task ReceiveLoopAsync(CancellationToken ct)
    {
        var buffer = new byte[8192];
        try
        {
            while (_ws != null && _ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
            {
                using var ms = new MemoryStream();
                WebSocketReceiveResult result;
                do
                {
                    result = await _ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct);
                    if (result.MessageType == WebSocketMessageType.Close) return;
                    ms.Write(buffer, 0, result.Count);
                } while (!result.EndOfMessage);

                var json = Encoding.UTF8.GetString(ms.ToArray());
                var packet = JsonSerializer.Deserialize<RconPacket>(json);
                if (packet != null && _pendingCommands.TryRemove(packet.Identifier, out var tcs))
                {
                    tcs.TrySetResult(packet.Message);
                }
            }
        }
        catch { }
    }

    public async Task<string> SendCommandAsync(string command, int timeoutMs = 4000)
    {
        if (!IsConnected || _ws == null)
            return _config.IsEn ? "Rust server is not responding via WebRCON." : "Сервер Rust не отвечает по WebRCON.";

        int id = Interlocked.Increment(ref _packetIdCounter);
        var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingCommands[id] = tcs;

        var packet = new RconPacket { Identifier = id, Message = command };
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(packet));

        await _ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);

        var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(timeoutMs));
        if (completedTask == tcs.Task)
            return await tcs.Task;

        _pendingCommands.TryRemove(id, out _);
        return _config.IsEn ? "Server response timeout." : "Таймаут ответа от сервера.";
    }
}
