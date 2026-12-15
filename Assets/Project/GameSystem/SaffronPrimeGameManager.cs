using SaffronLibrary.Prime.Systems.Bus;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;
using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Events;
using SaffronLibrary.Prime.Systems.Queries;
using SaffronLibrary.Prime.Systems.Queries.Interfaces;
using SaffronLibrary.Prime.Systems.Scheduler;
using SaffronLibrary.Prime.Systems.Signals;
using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Coordinates Saffron Prime's Game system, as a plain C# class owned by SaffronPrimeGameFlowController.
///
/// Responsibilities:
/// - Route the messages passed on by SaffronPrimeGameFlowController.
/// - Hold the ScoreTracker and TargetPool, and decide what each does and when.
/// - Take the target pool when it registers itself with a Register command.
/// - Initialize the game once every system is ready, by creating the targets and raising GameSystemReady.
/// - Start each round, by resetting the score and scheduling the target spawns and the round countdown,
///   both for the first round and when a Restart command arrives.
/// - Raise the round's Started and Ended events from the countdown's start and end actions.
/// - End the round when the Scheduler reports the countdown has ended, by hiding the targets, cancelling the
///   scheduled jobs and asking the UI to open the results panel.
/// - Answer queries for the score.
/// - When a target is tapped, hide it, add a point and announce the new score.
///
/// Usage:
/// - Created by SaffronPrimeGameFlowController, which calls it for every Game command and query, UI and Scheduler event, and the SystemsReady signal.
/// - Relies on the target pool registering before SystemsReady, which SaffronPrimeInitializationManager's execution order guarantees.
/// - Holds no game rules itself. Those live in ScoreTracker and the pool.
/// - Time belongs to the Scheduler. The Game only recognizes its countdown by correlation ID and reacts when it ends.
/// - Restarts in place, without reloading the scene, since every round starts from the countdown's Started event.
/// - Not a MonoBehaviour, so it isn't attached to a GameObject.
/// </summary>
public class SaffronPrimeGameManager
{
    /// <summary>
    /// Tracks the score, created with the manager.
    /// </summary>
    private readonly ScoreTracker scoreTracker = new ScoreTracker();

    /// <summary>
    /// The target pool in the scene, set when it registers itself, before SystemsReady is raised.
    /// </summary>
    private TargetPool targetPool;

    /// <summary>
    /// The correlation ID of the current round's countdown job, kept when the job is built,
    /// so the Game can recognize the countdown in Scheduler events.
    /// </summary>
    private int? countdownCorrelationId;

    /// <summary>
    /// Initializes the game once the SystemsReady signal is raised. Creates the pool's targets,
    /// raises GameSystemReady so other systems know the Game is ready, then starts the first round.
    /// </summary>
    public void InitializeGame()
    {
        targetPool.CreateTargets();

        BusUtility.Raise(new Signal(GameSignals.GameSystemReady));

        StartRound();
    }

    /// <summary>
    /// Starts a round. Resets the score, then schedules the target spawns and the round countdown.
    /// </summary>
    private void StartRound()
    {
        scoreTracker.Reset();

        ScheduleTargetSpawns();
        ScheduleCountdown();
    }

    /// <summary>
    /// Handles a Game domain command passed on by SaffronPrimeGameFlowController, routed by its verb and subject.
    /// Registers the target pool on Register with subject Pool, starts a new round on Restart with subject Round,
    /// and ignores anything else.
    /// </summary>
    /// <param name="cmd">The command to handle.</param>
    public void ProcessCommand(ICommand cmd)
    {
        var verb = (GameCommandVerb)cmd.Verb;
        cmd.Params.TryGet(GameKeys.Subject, out var subject);

        switch (verb)
        {
            case GameCommandVerb.Register:
                switch (subject)
                {
                    case GameSubjects.Pool:
                        RegisterTargetPool(cmd);
                        break;
                }
                break;

            case GameCommandVerb.Restart:
                switch (subject)
                {
                    case GameSubjects.Round:
                        StartRound();
                        break;
                }
                break;
        }
    }

    /// <summary>
    /// Keeps the target pool carried by a Register command. Does nothing if the command carries none.
    /// </summary>
    /// <param name="cmd">The Register command, carrying the target pool.</param>
    private void RegisterTargetPool(ICommand cmd)
    {
        if (cmd.Params.TryGet(GameKeys.TargetPool, out var pool))
            targetPool = pool;
    }

    /// <summary>
    /// Answers a Game domain query passed on by SaffronPrimeGameFlowController, routed by its verb and subject.
    /// Answers Get with subject Score with the current score, under GameKeys.Score, and leaves any other query unanswered.
    /// </summary>
    /// <param name="query">The query to answer.</param>
    public void ProcessQuery(IQuery query)
    {
        var verb = query.Verb;
        query.Params.TryGet(GameKeys.Subject, out var subject);

        switch (verb)
        {
            case QueryVerb.Get:
                switch (subject)
                {
                    case GameSubjects.Score:
                        query.Result.Set(GameKeys.Score, scoreTracker.Score);
                        break;
                }
                break;
        }
    }

    /// <summary>
    /// Asks the Scheduler to call the target pool's SpawnTarget every SpawnInterval seconds, starting straight away.
    /// The job repeats until it's cancelled, or until the target pool no longer exists.
    /// </summary>
    private void ScheduleTargetSpawns()
    {
        var job = CallbackJobBuilder.Create(targetPool.SpawnTarget)
            .Every(SaffronPrimeGameConstants.SpawnInterval)
            .WhileAlive(HasTargetPool)
            .Build();

        SchedulerCommandMessageBuilder.Create(SchedulerCommandVerbs.Schedule, SchedulerSubject.Job)
            .AddParam(SchedulerKeys.Job, job)
            .BuildMessage()
            .Send();
    }

    /// <summary>
    /// Asks the Scheduler to run the round countdown, a job with no work of its own that runs every
    /// CountdownInterval seconds, RoundTime times. Its start and end actions raise the round's Started and Ended events.
    /// Keeps the job's correlation ID before scheduling it, so the Game can recognize it when it ends.
    /// </summary>
    private void ScheduleCountdown()
    {
        var job = CallbackJobBuilder.Create()
            .Every(SaffronPrimeGameConstants.CountdownInterval, SaffronPrimeGameConstants.RoundTime)
            .WhileAlive(HasTargetPool)
            .OnStarted(RaiseRoundStarted)
            .OnEnded(RaiseRoundEnded)
            .Build();

        countdownCorrelationId = job.JobMetaData.CorrelationId;

        SchedulerCommandMessageBuilder.Create(SchedulerCommandVerbs.Schedule, SchedulerSubject.Job)
            .AddParam(SchedulerKeys.Job, job)
            .BuildMessage()
            .Send();
    }

    /// <summary>
    /// Raises a Game Started event with subject Round, carrying the countdown's correlation ID,
    /// so listeners such as the timer panel can follow the countdown's ticks. Run by the countdown's start action.
    /// </summary>
    private void RaiseRoundStarted()
    {
        GameEventMessageBuilder.Create(GameEventVerb.Started, GameSubjects.Round)
            .AddParam(CoreParamKeys.CorrelationId, countdownCorrelationId.Value)
            .BuildMessage()
            .Send();
    }

    /// <summary>
    /// Raises a Game Ended event with subject Round, for other systems to react to the round ending.
    /// Run by the countdown's end action.
    /// </summary>
    private void RaiseRoundEnded()
    {
        GameEventMessageBuilder.Create(GameEventVerb.Ended, GameSubjects.Round)
            .BuildMessage()
            .Send();
    }

    /// <summary>
    /// Returns true while the target pool exists. Used as the spawn and countdown jobs' KeepRunning condition,
    /// so the Scheduler removes them once the pool is destroyed, such as when the scene unloads.
    /// </summary>
    /// <returns>True if the target pool still exists, false once it's destroyed.</returns>
    private bool HasTargetPool()
    {
        return targetPool != null;
    }

    /// <summary>
    /// Handles an event passed on by SaffronPrimeGameFlowController, routed by its domain.
    /// Passes UI events to ProcessUIEvent and Scheduler events to ProcessSchedulerEvent.
    /// </summary>
    /// <param name="e">The event to handle.</param>
    public void ProcessEvent(Event e)
    {
        switch (e.TargetDomain)
        {
            case Domain.UI:
                ProcessUIEvent(e);
                break;

            case Domain.Scheduler:
                ProcessSchedulerEvent(e);
                break;
        }
    }

    /// <summary>
    /// Handles a UI event, routed by its verb. Passes Clicked events on to HandleClicked, and ignores anything else.
    /// </summary>
    /// <param name="e">The UI event to handle.</param>
    private void ProcessUIEvent(Event e)
    {
        var verb = (UIEventVerb)e.Verb;

        switch (verb)
        {
            case UIEventVerb.Clicked:
                HandleClicked(e);
                break;
        }
    }

    /// <summary>
    /// Handles a Clicked event, routed by its tag. Passes target taps on to HandleTargetClicked,
    /// and ignores anything else, such as background taps or untagged clicks.
    /// </summary>
    /// <param name="e">The Clicked event to handle.</param>
    private void HandleClicked(Event e)
    {
        e.Params.TryGet(CoreParamKeys.Tag, out var tag);

        switch (tag)
        {
            case SaffronPrimeUIConstants.Tag.Target:
                HandleTargetClicked(e);
                break;
        }
    }

    /// <summary>
    /// Hides the tapped target, found by the ID the event carries, adds a point and announces the new score
    /// with a Game Updated event with subject Score. Does nothing if the event carries no ID.
    /// </summary>
    /// <param name="e">The Clicked event, carrying the target's ID.</param>
    private void HandleTargetClicked(Event e)
    {
        if (e.Params.TryGet(CoreParamKeys.ID, out var id))
        {
            targetPool.HideTarget(id);
            scoreTracker.AddPoint();

            GameEventMessageBuilder.Create(GameEventVerb.Updated, GameSubjects.Score)
                .AddParam(GameKeys.Score, scoreTracker.Score)
                .BuildMessage()
                .Send();
        }
    }

    /// <summary>
    /// Handles a Scheduler event, routed by its verb and subject. Passes a job's Ended event on to HandleJobEnded,
    /// and ignores anything else.
    /// </summary>
    /// <param name="e">The Scheduler event to handle.</param>
    private void ProcessSchedulerEvent(Event e)
    {
        var verb = (SchedulerEventVerb)e.Verb;
        e.Params.TryGet(SchedulerKeys.Subject, out var subject);

        switch (verb)
        {
            case SchedulerEventVerb.Ended:
                switch (subject)
                {
                    case SchedulerSubject.Job:
                        HandleJobEnded(e);
                        break;
                }
                break;
        }
    }

    /// <summary>
    /// Ends the round when the job that ended carries the round countdown's correlation ID.
    /// Ignores any other job ending.
    /// </summary>
    /// <param name="e">The Ended event, carrying the job's metadata.</param>
    private void HandleJobEnded(Event e)
    {
        if (e.Params.TryGet(SchedulerKeys.JobMetadata, out var metadata)
            && (countdownCorrelationId.HasValue && metadata.CorrelationId == countdownCorrelationId))
        {
            EndRound();
        }
    }

    /// <summary>
    /// Ends the round. Hides every target, so none can be tapped after time is up or carry into the next round,
    /// cancels every scheduled job, which stops the target spawns, then sends a UI Open request
    /// carrying the command to open the results panel.
    /// </summary>
    private void EndRound()
    {
        targetPool.HideTargets();

        SchedulerCommandMessageBuilder.Create(SchedulerCommandVerbs.Cancel, SchedulerSubject.Job)
            .BuildMessage()
            .Send();

        UIRequestMessageBuilder.Create(UICommandVerb.Open, UISubjects.Panel)
            .AddParam(CoreParamKeys.Key, SaffronPrimeUIConstants.RegistrationKey.ResultsPanel)
            .BuildMessage()
            .BuildRequest(UIRequestVerb.Open)
            .Send();
    }
}