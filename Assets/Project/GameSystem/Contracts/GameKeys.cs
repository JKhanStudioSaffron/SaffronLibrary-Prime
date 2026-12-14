using SaffronLibrary.Prime.Systems.Param.Interfaces;

/// <summary>
/// Saffron Prime's typed param keys for Game messages.
/// Each key's type sets the type of the value it carries.
/// </summary>
public static class GameKeys
{
    /// <summary>
    /// Carries what a Game message is about, such as the round or the score.
    /// Added by every Game message builder when the builder is created.
    /// </summary>
    public static readonly ParamKey<GameSubjects> Subject =
        new(GameKeyNames.GameSubject);

    /// <summary>
    /// Carries the score, in the score changed event and as the answer to the score query.
    /// </summary>
    public static readonly ParamKey<int> Score =
        new(GameKeyNames.Score);

    /// <summary>
    /// Carries the target pool, sent by TargetPool in its Register command so the Game system can use it.
    /// </summary>
    public static readonly ParamKey<TargetPool> TargetPool =
        new(GameKeyNames.TargetPool);
}