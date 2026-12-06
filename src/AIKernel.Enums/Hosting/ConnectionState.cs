namespace AIKernel.Dtos.Hosting;

/// <summary>[EN] Last observed connection state. [JA] 接続監視で最後に確認した状態です。</summary>
public enum ConnectionState
{
    /// <summary>No completed heartbeat observation is available for this profile.</summary>
    Unchecked,
    /// <summary>The monitor has started the first heartbeat check.</summary>
    Connecting,
    /// <summary>The heartbeat reported online and matched both the service and the server identifier.</summary>
    Online,
    /// <summary>The endpoint could not be reached or did not return a usable online heartbeat.</summary>
    Unavailable,
    /// <summary>The endpoint rejected the heartbeat request with HTTP 401 or 403.</summary>
    Unauthorized,
    /// <summary>The returned heartbeat did not identify the service and server expected by the profile.</summary>
    IdentityMismatch
}
