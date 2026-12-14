using SaffronLibrary.Prime.Systems.Contracts;

/// <summary>
/// Purpose:
/// Coordinates the timer panel, tying its logic and its display together so neither does both jobs.
///
/// Responsibilities:
/// - Show the timer panel with the full round time once the Game is ready.
/// - Receive the Scheduler's countdown ticks, and update TimerPanelUIManager with the time TimerPanelLogicManager gives.
///
/// Usage:
/// - Add it to the same GameObject as TimerPanelUIManager, and assign that component to its UI Manager field.
/// - Subscribes to its messages through PanelCoordinator, so it isn't registered with any flow controller.
/// </summary>
public class TimerPanelCoordinator : PanelCoordinator<TimerPanelUIManager>
{
    /// <summary>
    /// Holds the time shown on the panel and formats it as text, created with the coordinator.
    /// </summary>
    private readonly TimerPanelLogicManager logicManager = new TimerPanelLogicManager();

    /// <summary>
    /// Listens to Scheduler events, where the countdown ticks are raised.
    /// </summary>
    protected override Domain EventDomain => Domain.Scheduler;

    /// <summary>
    /// Resets the time to the full round length and displays it, then shows the panel through the base.
    /// </summary>
    protected override void OnGameReady()
    {
        logicManager.Reset();

        uiManager.SetText(logicManager.GetTimeText());

        base.OnGameReady();
    }

    /// <summary>
    /// Handles a Scheduler event. Does nothing yet, since countdown ticks aren't handled until the round countdown is added.
    /// </summary>
    /// <param name="e">The Scheduler event to handle.</param>
    protected override void OnEvent(SaffronLibrary.Prime.Systems.Events.Event e)
    {
    }
}