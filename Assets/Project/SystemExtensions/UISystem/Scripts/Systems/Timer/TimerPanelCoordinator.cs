using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Events;
using SaffronLibrary.Prime.Systems.Scheduler;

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

    protected override void Awake()
    {
        base.Awake();

        eventBus.Register(Domain.Game, OnEvent);
        eventBus.Register(Domain.Scheduler, OnEvent);
    }

    /// <summary>
    /// Handles a Scheduler event. Does nothing yet, since countdown ticks aren't handled until the round countdown is added.
    /// </summary>
    /// <param name="e">The Scheduler event to handle.</param>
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

    private void StartCountdown(Event e)
    {
        if (e.Params.TryGet(CoreParamKeys.CorrelationId, out var correlationId))
        {
            logicManager.StartCountdown(correlationId);

            uiManager.SetText(logicManager.GetTimeText());
        }
    }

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

    private void HandleTimerTicked(Event e)
    {
        if (e.Params.TryGet(SchedulerKeys.JobMetadata, out var metadata) && logicManager.IsCountdownJob(metadata))
        {
            logicManager.CountDown();

            uiManager.SetText(logicManager.GetTimeText());
        }
    }

    private void OnDestroy()
    {
        eventBus.Unsubscribe(Domain.Game, OnEvent);
        eventBus.Unsubscribe(Domain.Scheduler, OnEvent);
    }
}