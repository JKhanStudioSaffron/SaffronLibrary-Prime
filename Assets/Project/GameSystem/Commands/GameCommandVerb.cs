/// <summary>
/// What a Game command asks the Game system to do.
/// Sent through GameCommandMessageBuilder, and read by the Game system by casting the command's verb back to this enum.
/// </summary>
public enum GameCommandVerb
{
    /// <summary>
    /// No action. The default value, never sent.
    /// </summary>
    None = 0,

    /// <summary>
    /// Restarts something, such as the round, given by the command's subject.
    /// </summary>
    Restart = 1,

    /// <summary>
    /// Registers something with the Game system, given by the command's subject.
    /// </summary>
    Register = 2,
}