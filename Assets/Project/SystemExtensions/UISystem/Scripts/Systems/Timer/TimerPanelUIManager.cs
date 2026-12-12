/// <summary>
/// Purpose:
/// Saffron Prime's timer panel, the UI component that shows the time left in a round.
///
/// Responsibilities:
/// - Register with the UI system under its TimerPanel registration key.
/// - Display the time left only. TimerPanelCoordinator decides when and what it shows.
///
/// Usage:
/// - Add it to a GameObject under the Canvas, alongside TimerPanelCoordinator, and keep that GameObject active so it registers in Start.
/// - Assign its CanvasGroup and timer text in the Inspector, through PanelUIManager's fields.
/// - Assign it to TimerPanelCoordinator's UI Manager field.
/// </summary>
public class TimerPanelUIManager : PanelUIManager
{
    /// <summary>
    /// The key this panel registers under with the UI system.
    /// </summary>
    public override string RegistrationKey => SaffronPrimeUIConstants.RegistrationKey.TimerPanel;
}