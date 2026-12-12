using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Saffron Prime's score panel, the UI component that shows the player's score during a round.
///
/// Responsibilities:
/// - Register with the UI system under its ScorePanel registration key.
/// - Display the score only. ScorePanelCoordinator decides when and what it shows.
///
/// Usage:
/// - Add it to the ScorePanelUIManager GameObject under the Canvas, alongside ScorePanelCoordinator, and keep that GameObject active so it registers in Start.
/// - Assign it to ScorePanelCoordinator's View field.
/// </summary>
public class ScorePanelUIManager : PanelUIManager
{
    /// <summary>
    /// The key this panel registers under with the UI system.
    /// </summary>
    public override string RegistrationKey => SaffronPrimeUIConstants.RegistrationKey.ScorePanel;
}