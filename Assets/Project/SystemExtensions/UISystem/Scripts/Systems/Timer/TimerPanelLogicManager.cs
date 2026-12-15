using SaffronLibrary.Prime.Systems.Scheduler;

/// <summary>
/// Purpose:
/// Holds the timer panel's logic, kept apart from its display so TimerPanelUIManager stays display only.
///
/// Responsibilities:
/// - Hold the time left in the round, set it to the full round length when a countdown starts, and lower it by one for each countdown tick.
/// - Keep the round countdown's correlation ID, and say whether a Scheduler job is that countdown.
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

    /// <summary>
    /// The correlation ID of the round's countdown job, set when the round starts. Null before the first round starts.
    /// </summary>
    private int? countdownCorrelationId;

    /// <summary>
    /// Starts a countdown, keeping the countdown's correlation ID and setting the time left to the full round length.
    /// </summary>
    /// <param name="correlationId">The correlation ID of the round's countdown job.</param>
    public void StartCountdown(int correlationId)
    {
        countdownCorrelationId = correlationId;
        timeLeft = SaffronPrimeGameConstants.RoundTime;
    }

    /// <summary>
    /// Returns whether a job's metadata carries the round countdown's correlation ID.
    /// </summary>
    /// <param name="metadata">The metadata of the job that ticked.</param>
    /// <returns>True if the job is the round's countdown, false otherwise or before a countdown has started.</returns>
    public bool HasCountdownCorrelationId(JobMetadata metadata)
    {
        return countdownCorrelationId.HasValue && metadata.CorrelationId == countdownCorrelationId;
    }

    /// <summary>
    /// Lowers the time left by one second, for one countdown tick.
    /// </summary>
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