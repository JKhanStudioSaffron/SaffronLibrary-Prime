using SaffronLibrary.Prime.Systems.Signals;

/// <summary>
/// Saffron Prime's Game signal keys, for one-off moments other systems wait for.
/// </summary>
public static class GameSignals
{
    /// <summary>
    /// Raised when the Game system has built its target pool and is ready for a round to start.
    /// Late subscribers are invoked immediately.
    /// </summary>
    public static readonly SignalKey GameSystemReady =
        new(GameSignalNames.GameSystemReady);
}