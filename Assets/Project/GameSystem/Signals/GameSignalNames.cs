/// <summary>
/// The names of Saffron Prime's Game signal keys, each prefixed with "game." so they never clash with another domain's signals.
/// Used only by GameSignals to create the keys.
/// </summary>
public static class GameSignalNames
{
    /// <summary>
    /// The prefix shared by every Game signal name.
    /// </summary>
    private const string Base = "game";

    /// <summary>
    /// The name of the signal raised when the Game system is ready for a round to start.
    /// </summary>
    public const string GameSystemReady = Base + ".systemready";
}