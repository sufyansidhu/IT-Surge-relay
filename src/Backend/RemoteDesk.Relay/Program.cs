using System.Collections.Concurrent;
using System.Net.WebSockets;

var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(15)
});

// Presence registry: DeviceId -> WebSocket
var onlineDevices = new ConcurrentDictionary<string, WebSocket>();

// Relay sessions: SessionId -> RelayPair
var activeRelaySessions = new ConcurrentDictionary<string, RelaySession>();

app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    TimestampUtc = DateTime.UtcNow,
    OnlineDevicesCount = onlineDevices.Count,
    ActiveRelaySessionsCount = activeRelaySessions.Count
}));

app.MapGet("/api/devices/online", () =>
{
    var onlineRelay = activeRelaySessions
        .Where(kvp => kvp.Value.HostSocket != null && kvp.Value.HostSocket.State == WebSocketState.Open)
        .Select(kvp => kvp.Key);

    var onlineSignaling = onlineDevices
        .Where(kvp => kvp.Value.State == WebSocketState.Open)
        .Select(kvp => kvp.Key);

    var allOnline = onlineRelay.Concat(onlineSignaling).Distinct().ToList();
    return Results.Ok(allOnline);
});

app.MapGet("/devices/online", () =>
{
    var onlineRelay = activeRelaySessions
        .Where(kvp => kvp.Value.HostSocket != null && kvp.Value.HostSocket.State == WebSocketState.Open)
        .Select(kvp => kvp.Key);

    var onlineSignaling = onlineDevices
        .Where(kvp => kvp.Value.State == WebSocketState.Open)
        .Select(kvp => kvp.Key);

    var allOnline = onlineRelay.Concat(onlineSignaling).Distinct().ToList();
    return Results.Ok(allOnline);
});

// Presence and signaling handler
async Task HandleSignaling(HttpContext context)
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    var deviceId = context.Request.Query["deviceId"].ToString();
    if (string.IsNullOrEmpty(deviceId))
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
    onlineDevices[deviceId] = webSocket;
    var buffer = new byte[1024];

    try
    {
        while (webSocket.State == WebSocketState.Open)
        {
            var result = await webSocket.ReceiveAsync(buffer, CancellationToken.None);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                break;
            }
        }
    }
    catch
    {
        // Disconnected
    }
    finally
    {
        onlineDevices.TryRemove(deviceId, out _);
        if (webSocket.State == WebSocketState.Open)
        {
            await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", CancellationToken.None);
        }
    }
}

// Zero-Knowledge Encrypted Relay Handler
async Task HandleRelay(HttpContext context)
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    var sessionId = context.Request.Query["sessionId"].ToString();
    var role = context.Request.Query["role"].ToString(); // "host" or "viewer"

    if (string.IsNullOrEmpty(sessionId) || (role != "host" && role != "viewer"))
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
    var session = activeRelaySessions.GetOrAdd(sessionId, id => new RelaySession(id));

    if (role == "host")
    {
        session.HostSocket = webSocket;
    }
    else
    {
        session.ViewerSocket = webSocket;
    }

    session.CheckStartPumping();

    try
    {
        // Wait until connection closes
        while (webSocket.State == WebSocketState.Open)
        {
            await Task.Delay(500);
        }
    }
    catch
    {
        // Disconnected
    }
    finally
    {
        session.OnDisconnected(role);

        if (session.HostSocket == null && session.ViewerSocket == null)
        {
            activeRelaySessions.TryRemove(sessionId, out _);
        }
    }
}

app.Map("/signaling", HandleSignaling);
app.Map("/ws/signaling", HandleSignaling);
app.Map("/relay", HandleRelay);
app.Map("/ws/relay", HandleRelay);

app.Run();

public sealed class RelaySession
{
    public string SessionId { get; }
    public WebSocket? HostSocket { get; set; }
    public WebSocket? ViewerSocket { get; set; }
    private CancellationTokenSource? _pumpCts;
    private readonly object _lock = new();

    public RelaySession(string sessionId)
    {
        SessionId = sessionId;
    }

    public void CheckStartPumping()
    {
        lock (_lock)
        {
            if (HostSocket == null || ViewerSocket == null ||
                HostSocket.State != WebSocketState.Open ||
                ViewerSocket.State != WebSocketState.Open)
            {
                return;
            }

            _pumpCts?.Cancel();
            _pumpCts?.Dispose();
            _pumpCts = new CancellationTokenSource();
            var ct = _pumpCts.Token;

            var host = HostSocket;
            var viewer = ViewerSocket;

            Task.Run(() => PumpTrafficAsync(host, viewer, ct));
            Task.Run(() => PumpTrafficAsync(viewer, host, ct));
        }
    }

    public void OnDisconnected(string role)
    {
        lock (_lock)
        {
            if (role == "host") HostSocket = null;
            else ViewerSocket = null;

            _pumpCts?.Cancel();
            _pumpCts?.Dispose();
            _pumpCts = null;
        }
    }

    private static async Task PumpTrafficAsync(WebSocket source, WebSocket target, CancellationToken ct)
    {
        var buffer = new byte[65536];
        try
        {
            while (!ct.IsCancellationRequested && source.State == WebSocketState.Open && target.State == WebSocketState.Open)
            {
                var result = await source.ReceiveAsync(buffer, ct);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    break;
                }

                await target.SendAsync(
                    new ReadOnlyMemory<byte>(buffer, 0, result.Count),
                    result.MessageType,
                    result.EndOfMessage,
                    ct);
            }
        }
        catch
        {
            // Socket error / client disconnected
        }
    }
}
