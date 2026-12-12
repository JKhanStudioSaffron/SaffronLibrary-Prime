/// <summary>
/// Purpose:
/// Saffron Prime's score panel, the UI component that shows the player's score during a round.
///
/// Responsibilities:
/// - Register with the UI system under its ScorePanel registration key.
/// - Display the score only. ScorePanelCoordinator decides when and what it shows.
///
/// Usage:
/// - Add it to a GameObject under the Canvas, alongside ScorePanelCoordinator, and keep that GameObject active so it registers in Start.
/// - Assign its CanvasGroup and score text in the Inspector, through PanelUIManager's fields.
/// - Assign it to ScorePanelCoordinator's UI Manager field.
/// </summary>
public class ScorePanelUIManager : PanelUIManager
{
    /// <summary>
    /// The key this panel registers under with the UI system.
    /// </summary>
    public override string RegistrationKey => SaffronPrimeUIConstants.RegistrationKey.ScorePanel;
}