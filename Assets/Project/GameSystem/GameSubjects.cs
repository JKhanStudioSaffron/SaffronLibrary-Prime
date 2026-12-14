/// <summary>
/// What a Game message is about.
/// Carried under GameKeys.Subject, and added by every Game message builder when the builder is created.
/// </summary>
public enum GameSubjects
{
    /// <summary>
    /// No subject. The default value, never sent.
    /// </summary>
    None = 0,

    /// <summary>
    /// The round, such as restarting it.
    /// </summary>
    Round = 1,

    /// <summary>
    /// The score, such as it being updated or asked for.
    /// </summary>
    Score = 2,

    /// <summary>
    /// An object pool, a set of reusable objects created up front.
    /// </summary>
    Pool = 3,
}