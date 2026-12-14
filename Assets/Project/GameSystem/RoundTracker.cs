/// <summary>
/// Purpose:
/// Tracks Saffron Prime's round, the Game's source of truth for how long is left in it.
///
/// Responsibilities:
/// - Hold the time left in the round.
/// - Count the time down each second, and say when the round is over.
///
/// Usage:
/// - Created and owned by SaffronPrimeGameManager, which calls it and acts on what it says.
/// - Plain C# class with no messaging, so it never sends messages or calls other trackers.
/// </summary>
public class RoundTracker
{
    /// <summary>
    /// The seconds left in the current round.
    /// </summary>
    private int timeLeft;

    /// <summary>
    /// Starts a round, setting the time left to the full round length.
    /// </summary>
    public void StartRound()
    {
        timeLeft = SaffronPrimeGameConstants.RoundTime;
    }
}