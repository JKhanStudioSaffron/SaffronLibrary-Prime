using SaffronLibrary.Prime.Systems.Scheduler;

/// <summary>
/// Purpose:
/// Holds the timer panel's logic, kept apart from its display so TimerPanelUIManager stays display only.
///
/// Responsibilities:
/// - Hold the time left in the round, reset it to the full round length, and lower it by one for each countdown tick.
/// - Ignore ticks from any Scheduler job other than the round's countdown job.
/// - Format the time left as the text the panel displays.
///
/// Usage:
/// - Created and owned by TimerPanelCoordinator, which asks it for the time to show before updating the view.
/// - Plain C# class, so it isn't attached to a GameObject.
/// </summary>
public class TimerPanelLogicManager
{
    /// <summary>
    /// The seconds left in the round, as shown on the panel.
    /// </summary>
    private int timeLeft;

    private int? countdownCorrelationId;

    public void StartCountdown(int correlationId)
    {
        countdownCorrelationId = correlationId;
        timeLeft = SaffronPrimeGameConstants.RoundTime;
    }

    public bool IsCountdownJob(JobMetadata metadata)
    {
        return countdownCorrelationId.HasValue && metadata.CorrelationId == countdownCorrelationId;
    }

    public void CountDown()
    {
        timeLeft--;
    }

    /// <summary>
    /// Returns the time left as the text the panel displays.
    /// </summary>
    /// <returns>The time left as text.</returns>
    public string GetTimeText()
    {
        return timeLeft.ToString();
    }
}