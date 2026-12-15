/// <summary>
/// What happened in the Game system, announced by a Game event.
/// Raised through GameEventMessageBuilder, and read by listeners by casting the event's verb back to this enum.
/// </summary>
public enum GameEventVerb
{
    /// <summary>
    /// Nothing happened. The default value, never raised.
    /// </summary>
    None = 0,

    /// <summary>
    /// Something was updated, such as the score, given by the event's subject.
    /// </summary>
    Updated = 1,

    /// <summary>
    /// Something started, such as a round, given by the event's subject.
    /// </summary>
    Started = 2,

    /// <summary>
    /// Something ended, such as a round, given by the event's subject.
    /// </summary>
    Ended = 3,
}