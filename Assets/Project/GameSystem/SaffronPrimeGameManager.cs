using SaffronLibrary.Prime.Systems.Bus;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;
using SaffronLibrary.Prime.Systems.Scheduler;
using SaffronLibrary.Prime.Systems.Signals;

/// <summary>
/// Purpose:
/// Coordinates Saffron Prime's Game system, as a plain C# class owned by SaffronPrimeGameFlowController.
///
/// Responsibilities:
/// - Route the messages passed on by SaffronPrimeGameFlowController.
/// - Hold the ScoreTracker, RoundTracker and TargetPool, and decide what each does and when.
/// - Take the target pool when it registers itself with a Register command.
/// - Initialize the game once every system is ready, by creating the targets and raising GameSystemReady.
///
/// Usage:
/// - Created by SaffronPrimeGameFlowController, which calls it for every Game command, UI event and the SystemsReady signal.
/// - Relies on the target pool registering before SystemsReady, which SaffronPrimeInitializationManager's execution order guarantees.
/// - Holds no game rules itself. Those live in the trackers and the pool.
/// - Not a MonoBehaviour, so it isn't attached to a GameObject.
/// </summary>
public class SaffronPrimeGameManager
{
    /// <summary>
    /// Tracks the score, created with the manager.
    /// </summary>
    private readonly ScoreTracker scoreTracker = new ScoreTracker();

    /// <summary>
    /// Tracks the round and its time left, created with the manager.
    /// </summary>
    private readonly RoundTracker roundTracker = new RoundTracker();

    /// <summary>
    /// The target pool in the scene, set when it registers itself, before SystemsReady is raised.
    /// </summary>
    private TargetPool targetPool;

    /// <summary>
    /// Initializes the game once the SystemsReady signal is raised. Creates the pool's targets,
    /// then raises GameSystemReady so other systems know the Game is ready for a round.
    /// </summary>
    public void InitializeGame()
    {
        targetPool.CreateTargets();

        BusUtility.Raise(new Signal(GameSignals.GameSystemReady));

        ScheduleTargetSpawns();
    }

    /// <summary>
    /// Handles a Game domain command passed on by SaffronPrimeGameFlowController, routed by its verb and subject.
    /// Registers the target pool on Register with subject Pool, and ignores anything else.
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

    private void ScheduleTargetSpawns()
    {
        var config = new Config(0f, SaffronPrimeGameConstants.SpawnInterval);
        var metadata = new JobMetadata(config, keepRunning: HasTargetPool);
        var job = new CallbackJob(metadata, targetPool.SpawnTarget);

        SchedulerCommandMessageBuilder.Create(SchedulerCommandVerbs.Schedule, SchedulerSubject.Job)
            .AddParam(SchedulerKeys.Job, job)
            .BuildMessage()
            .Send();
    }

    private bool HasTargetPool()
    {
        return targetPool != null;
    }

    /// <summary>
    /// Handles a UI event passed on by SaffronPrimeGameFlowController, such as a target or background tap.
    /// </summary>
    /// <param name="e">The event to handle.</param>
    public void ProcessEvent(SaffronLibrary.Prime.Systems.Events.Event e)
    {
    }
}