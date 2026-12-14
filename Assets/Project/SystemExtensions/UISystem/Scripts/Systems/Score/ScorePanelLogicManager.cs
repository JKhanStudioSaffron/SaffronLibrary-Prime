/// <summary>
/// Purpose:
/// Holds the score panel's logic, kept apart from its display so ScorePanelCoordinator stays display only.
///
/// Responsibilities:
/// - Hold the score the panel shows, and work out each new value from the score events it is given.
///
/// Usage:
/// - Created and owned by ScorePanelCoordinator, which asks it for the value to show before updating the view.
/// - Plain C# class, so it isn't attached to a GameObject.
/// </summary>
public class ScorePanelLogicManager
{
    private int score;

    public void SetScore(int newScore)
    {
        score = newScore;
    }

    public string GetScoreText()
    {
        return score.ToString();
    }
}