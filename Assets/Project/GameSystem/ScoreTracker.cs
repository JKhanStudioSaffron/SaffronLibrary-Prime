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
/// - Plain C# class with no messaging, so it never sends messages itself.
/// </summary>
public class ScoreTracker
{
    /// <summary>
    /// The player's score in the current round. Only changed by this class.
    /// </summary>
    public int Score { get; private set; }

    /// <summary>
    /// Resets the score to 0, for the start of a round.
    /// </summary>
    public void Reset()
    {
        Score = 0;
    }

    /// <summary>
    /// Adds one point to the score, for a target hit.
    /// </summary>
    public void AddPoint()
    {
        Score++;
    }
}