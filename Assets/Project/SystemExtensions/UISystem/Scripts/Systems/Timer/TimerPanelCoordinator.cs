using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Events;
using SaffronLibrary.Prime.Systems.Scheduler;

/// <summary>
/// Purpose:
/// Coordinates the timer panel, tying its logic and its display together so neither does both jobs.
///
/// Responsibilities:
/// - Show the timer panel once the Game is ready.
/// - Start the countdown when a round starts, keeping the round countdown's correlation ID and showing the full round time.
/// - Count down on each Scheduler tick from the round countdown, and update TimerPanelUIManager with the time TimerPanelLogicManager gives.
///
/// Usage:
/// - Add it to the same GameObject as TimerPanelUIManager, and assign that component to its UI Manager field.
/// - Subscribes to Game and Scheduler events itself in Awake, so it isn't registered with any flow controller.
/// - Driven by the Scheduler's ticks, so the Scheduler stays the source of truth for time.
/// </summary>
public class TimerPanelCoordinator : PanelCoordinator<TimerPanelUIManager>
{
    /// <summary>
    /// Holds the time shown on the panel and the countdown's correlation ID, and formats the time as text, created with the coordinator.
    /// </summary>
    private readonly TimerPanelLogicManager logicManager = new TimerPanelLogicManager();

    /// <summary>
    /// Runs the base setup, then subscribes to Game events, where the round starts,
    /// and Scheduler events, where the countdown ticks.
    /// </summary>
    protected override void Awake()
    {
        base.Awake();

        eventBus.Register(Domain.Game, OnEvent);
        eventBus.Register(Domain.Scheduler, OnEvent);
    }

    /// <summary>
    /// Handles an event, routed by its domain. Passes Game events to HandleGameEvent
    /// and Scheduler events to HandleSchedulerEvent.
    /// </summary>
    /// <param name="e">The event to handle.</param>
    private void OnEvent(Event e)
    {
        var domain = e.TargetDomain;

        switch (domain)
        {
            case Domain.Game:
                HandleGameEvent(e);
                break;

            case Domain.Scheduler:
                HandleSchedulerEvent(e);
                break;
        }
    }

    /// <summary>
    /// Handles a Game event, routed by its verb and subject. Starts the countdown when a round starts, and ignores anything else.
    /// </summary>
    /// <param name="e">The Game event to handle.</param>
    private void HandleGameEvent(Event e)
    {
        var verb = (GameEventVerb)e.Verb;
        e.Params.TryGet(GameKeys.Subject, out var subject);

        switch (verb)
        {
            case GameEventVerb.Started:
                switch (subject)
                {
                    case GameSubjects.Round:
                        StartCountdown(e);
                        break;
                }
                break;
        }
    }

    /// <summary>
    /// Starts the countdown with the correlation ID the round's Started event carries, and shows the full round time.
    /// Does nothing if the event carries no correlation ID.
    /// </summary>
    /// <param name="e">The round's Started event, carrying the countdown's correlation ID.</param>
    private void StartCountdown(Event e)
    {
        if (e.Params.TryGet(CoreParamKeys.CorrelationId, out var correlationId))
        {
            logicManager.StartCountdown(correlationId);

            uiManager.SetText(logicManager.GetTimeText());
        }
    }

    /// <summary>
    /// Handles a Scheduler event, routed by its verb and subject. Passes timer ticks on to HandleTimerTicked, and ignores anything else.
    /// </summary>
    /// <param name="e">The Scheduler event to handle.</param>
    private void HandleSchedulerEvent(Event e)
    {
        var verb = (SchedulerEventVerb)e.Verb;
        e.Params.TryGet(SchedulerKeys.Subject, out var subject);

        switch (verb)
        {
            case SchedulerEventVerb.Ticked:
                switch (subject)
                {
                    case SchedulerSubject.Timer:
                        HandleTimerTicked(e);
                        break;
                }
                break;
        }
    }

    /// <summary>
    /// Counts down by one and shows the new time, but only for ticks from the round countdown,
    /// recognized by its correlation ID. Ignores ticks from any other job, such as the target spawns.
    /// </summary>
    /// <param name="e">The Ticked event, carrying the job's metadata.</param>
    private void HandleTimerTicked(Event e)
    {
        if (e.Params.TryGet(SchedulerKeys.JobMetadata, out var metadata) && logicManager.HasCountdownCorrelationId(metadata))
        {
            logicManager.CountDown();

            uiManager.SetText(logicManager.GetTimeText());
        }
    }

    /// <summary>
    /// Unsubscribes from Game and Scheduler events when the panel is destroyed.
    /// </summary>
    private void OnDestroy()
    {
        eventBus.Unsubscribe(Domain.Game, OnEvent);
        eventBus.Unsubscribe(Domain.Scheduler, OnEvent);
    }
}