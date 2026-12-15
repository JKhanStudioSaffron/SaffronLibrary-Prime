/// <summary>
/// Purpose:
/// Holds the score panel's logic, kept apart from its display so ScorePanelUIManager stays display only.
///
/// Responsibilities:
/// - Hold the score the panel shows, as last sent by the Game.
/// - Reset the score to 0 when a round starts.
/// - Format the score as the text the panel displays.
///
/// Usage:
/// - Created and owned by ScorePanelCoordinator, which gives it each new score, resets it on each round start,
///   and asks it for the text to show.
/// - Plain C# class, so it isn't attached to a GameObject.
/// </summary>
public class ScorePanelLogicManager
{
    /// <summary>
    /// The score shown on the panel. Starts at 0.
    /// </summary>
    private int score;

    /// <summary>
    /// Stores the score to show.
    /// </summary>
    /// <param name="newScore">The score sent by the Game.</param>
    public void SetScore(int newScore)
    {
        score = newScore;
    }

    /// <summary>
    /// Returns the score as the text the panel displays.
    /// </summary>
    /// <returns>The score as text.</returns>
    public string GetScoreText()
    {
        return score.ToString();
    }

    /// <summary>
    /// Resets the score shown on the panel to 0, for the start of a round.
    /// </summary>
    public void Reset()
    {
        score = 0;
    }
}