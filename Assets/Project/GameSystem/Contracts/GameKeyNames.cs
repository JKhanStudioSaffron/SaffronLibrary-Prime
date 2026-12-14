/// <summary>
/// The names of Saffron Prime's Game param keys, each prefixed with "game." so they never clash with another domain's keys.
/// Used only by GameKeys to create the keys.
/// </summary>
public static class GameKeyNames
{
    /// <summary>
    /// The prefix shared by every Game key name.
    /// </summary>
    private const string Base = "game";

    /// <summary>
    /// The name of the key carrying a Game message's subject.
    /// </summary>
    public const string GameSubject = Base + ".subject";

    /// <summary>
    /// The name of the key carrying the score.
    /// </summary>
    public const string Score = Base + ".score";

    public const string TargetPool = Base + ".targetpool";
}