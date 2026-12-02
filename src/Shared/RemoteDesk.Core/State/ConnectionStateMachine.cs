using Microsoft.Extensions.Logging;

namespace RemoteDesk.Core.State;

public sealed class ConnectionStateChangedEventArgs : EventArgs
{
    public ConnectionState OldState { get; }
    public ConnectionState NewState { get; }
    public string? Reason { get; }

    public ConnectionStateChangedEventArgs(ConnectionState oldState, ConnectionState newState, string? reason)
    {
        OldState = oldState;
        NewState = newState;
        Reason = reason;
    }
}

public interface IConnectionStateMachine
{
    ConnectionState CurrentState { get; }
    bool CanTransitionTo(ConnectionState targetState);
    bool TryTransitionTo(ConnectionState targetState, string? reason = null);
    void TransitionTo(ConnectionState targetState, string? reason = null);
    void Reset();
    event EventHandler<ConnectionStateChangedEventArgs>? StateChanged;
}

public sealed class ConnectionStateMachine : IConnectionStateMachine
{
    private readonly ILogger<ConnectionStateMachine>? _logger;
    private readonly object _syncLock = new();
    private ConnectionState _currentState = ConnectionState.Disconnected;

    public ConnectionState CurrentState
    {
        get
        {
            lock (_syncLock)
            {
                return _currentState;
            }
        }
    }

    public event EventHandler<ConnectionStateChangedEventArgs>? StateChanged;

    public ConnectionStateMachine(ILogger<ConnectionStateMachine>? logger = null)
    {
        _logger = logger;
    }

    public bool CanTransitionTo(ConnectionState targetState)
    {
        lock (_syncLock)
        {
            return IsValidTransition(_currentState, targetState);
        }
    }

    public bool TryTransitionTo(ConnectionState targetState, string? reason = null)
    {
        lock (_syncLock)
        {
            if (!IsValidTransition(_currentState, targetState))
            {
                _logger?.LogWarning("Invalid state transition rejected: {OldState} -> {NewState}. Reason: {Reason}",
                    _currentState, targetState, reason ?? "None");
                return false;
            }

            var oldState = _currentState;
            _currentState = targetState;
            _logger?.LogInformation("Connection state changed: {OldState} -> {NewState}. Reason: {Reason}",
                oldState, targetState, reason ?? "Normal");

            Task.Run(() => StateChanged?.Invoke(this, new ConnectionStateChangedEventArgs(oldState, targetState, reason)));
            return true;
        }
    }

    public void TransitionTo(ConnectionState targetState, string? reason = null)
    {
        if (!TryTransitionTo(targetState, reason))
        {
            throw new InvalidOperationException($"Cannot transition from state '{CurrentState}' to '{targetState}'.");
        }
    }

    public void Reset()
    {
        lock (_syncLock)
        {
            var oldState = _currentState;
            _currentState = ConnectionState.Disconnected;
            if (oldState != ConnectionState.Disconnected)
            {
                _logger?.LogInformation("State machine reset to Disconnected from {OldState}", oldState);
                Task.Run(() => StateChanged?.Invoke(this, new ConnectionStateChangedEventArgs(oldState, ConnectionState.Disconnected, "Reset")));
            }
        }
    }

    private static bool IsValidTransition(ConnectionState from, ConnectionState to)
    {
        if (from == to) return true;

        // Disconnecting / cleanup is always permitted from any state
        if (to == ConnectionState.Disconnected) return true;

        return from switch
        {
            ConnectionState.Disconnected => to == ConnectionState.Connecting,
            ConnectionState.Connecting => to is ConnectionState.Authenticating or ConnectionState.Failed,
            ConnectionState.Authenticating => to is ConnectionState.Negotiating or ConnectionState.Failed or ConnectionState.Reconnecting,
            ConnectionState.Negotiating => to is ConnectionState.Connected or ConnectionState.Failed or ConnectionState.Reconnecting,
            ConnectionState.Connected => to is ConnectionState.Reconnecting or ConnectionState.Failed,
            ConnectionState.Reconnecting => to is ConnectionState.Authenticating or ConnectionState.Connecting or ConnectionState.Connected or ConnectionState.Failed,
            ConnectionState.Failed => to is ConnectionState.Connecting or ConnectionState.Reconnecting,
            _ => false
        };
    }
}
