/// <summary>
/// Purpose:
/// Holds the timer panel's logic, kept apart from its display so TimerPanelUIManager stays display only.
///
/// Responsibilities:
/// - Hold the time left in the round, and lower it by one for each countdown tick.
/// - Ignore ticks from any Scheduler job other than the round's countdown job.
///
/// Usage:
/// - Created and owned by TimerPanelCoordinator, which asks it for the time to show before updating the view.
/// - Plain C# class, so it isn't attached to a GameObject.
/// </summary>
public class TimerPanelLogicManager
{
    private int timeLeft;

    public void Reset()
    {
        timeLeft = SaffronPrimeGameConstants.RoundTime;
    }

    public string GetTimeText()
    {
        return timeLeft.ToString();
    }
}