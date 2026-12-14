using SaffronLibrary.Prime.Systems.Contracts;

/// <summary>
/// Purpose:
/// Coordinates the timer panel, tying its logic and its display together so neither does both jobs.
///
/// Responsibilities:
/// - Receive the messages that affect the timer panel, such as the round starting and the Scheduler's countdown ticks.
/// - Ask TimerPanelLogicManager for the time to show, then update TimerPanelUIManager with it.
///
/// Usage:
/// - Add it to the same GameObject as TimerPanelUIManager, and assign that component to its UI Manager field.
/// - Subscribes to its messages itself, so it isn't registered with any flow controller.
/// </summary>
public class TimerPanelCoordinator : PanelCoordinator<TimerPanelUIManager>
{
    private readonly TimerPanelLogicManager logicManager = new TimerPanelLogicManager();

    protected override Domain EventDomain => Domain.Scheduler;

    protected override void OnGameReady()
    {
        logicManager.Reset();

        uiManager.SetText(logicManager.GetTimeText());

        base.OnGameReady();
    }

    protected override void OnEvent(SaffronLibrary.Prime.Systems.Events.Event e)
    {
    }
}