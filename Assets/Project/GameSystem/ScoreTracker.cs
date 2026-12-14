/// <summary>
/// Purpose:
/// Tracks Saffron Prime's score, the Game's source of truth for the player's points.
///
/// Responsibilities:
/// - Hold the score.
/// - Add a point on each hit, reset it when a round starts, and return it when asked.
///
/// Usage:
/// - Created and owned by SaffronPrimeGameManager, which calls it and acts on what it returns.
/// - Plain C# class with no messaging, so it never sends messages or calls other trackers.
/// </summary>
public class ScoreTracker
{
    public int Score { get; private set; }

    public void Reset()
    {
        Score = 0;
    }
}