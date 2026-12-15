using SaffronLibrary.Prime.Systems.Flow;
using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Application;
using SaffronLibrary.Prime.Systems.Bus.Events;
using SaffronLibrary.Prime.Systems.Bus.Signals;
using SaffronLibrary.Prime.Systems.Signals;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;
using SaffronLibrary.Prime.Systems.Events;
using SaffronLibrary.Prime.Systems.Bus.Queries;
using SaffronLibrary.Prime.Systems.Queries.Interfaces;

/// <summary>
/// Purpose:
/// Saffron Prime's Game domain flow controller, connecting the buses to SaffronPrimeGameManager.
///
/// Responsibilities:
/// - Own Domain.Game, so Game commands are routed to it, and pass them to SaffronPrimeGameManager.
/// - Register as the Game domain's query handler, and pass Game queries, such as for the score, to SaffronPrimeGameManager.
/// - Subscribe to UI events, such as target and background taps, and pass them to SaffronPrimeGameManager.
/// - Subscribe to Scheduler events, such as a job ending, and pass them to SaffronPrimeGameManager.
/// - Run SaffronPrimeGameManager.InitializeGame once the SystemsReady signal is raised.
///
/// Usage:
/// - Attach it with AttachAddOnSystems in SaffronPrimeInitializationManager.RegisterSystems.
/// - Keeps no game logic of its own. Everything is handled by SaffronPrimeGameManager.
/// </summary>
public class SaffronPrimeGameFlowController : FlowController
{
    /// <summary>
    /// The domain this controller owns, Domain.Game.
    /// </summary>
    protected override Domain Domain => Domain.Game;

    /// <summary>
    /// The active EventBus, resolved from the service locator on each access.
    /// Used to subscribe to UI and Scheduler events.
    /// </summary>
    private EventBus eventBus => ServiceLocator.GetBusRegistry().EventBus;

    /// <summary>
    /// The active SignalBus, resolved from the service locator on each access.
    /// Used to run SaffronPrimeGameManager.InitializeGame once all systems are ready.
    /// </summary>
    private SignalBus signalBus => ServiceLocator.GetBusRegistry().SignalBus;

    /// <summary>
    /// The active QueryBus, resolved from the service locator on each access.
    /// Used to register as the Game domain's query handler.
    /// </summary>
    private QueryBus queryBus => ServiceLocator.GetBusRegistry().QueryBus;

    /// <summary>
    /// The game manager that coordinates the Game system, created with this controller.
    /// </summary>
    private readonly SaffronPrimeGameManager gameManager = new SaffronPrimeGameManager();

    /// <summary>
    /// Runs the base initialization that registers for Game commands, subscribes to UI and Scheduler events,
    /// registers as the Game domain's query handler, and wires the SystemsReady signal to SaffronPrimeGameManager.InitializeGame.
    /// </summary>
    public override void Init()
    {
        base.Init();

        eventBus.Register(Domain.UI, OnEvent);
        eventBus.Register(Domain.Scheduler, OnEvent);

        queryBus.Register(Domain, OnQuery);

        signalBus.WhenRaised(SaffronLibrarySignals.SystemsReady, gameManager.InitializeGame);
    }

    /// <summary>
    /// Passes Game domain commands to SaffronPrimeGameManager.
    /// </summary>
    /// <param name="cmd">The command to pass on.</param>
    protected override void HandleCommand(ICommand cmd)
    {
        gameManager.ProcessCommand(cmd);
    }

    /// <summary>
    /// Passes a UI or Scheduler event to SaffronPrimeGameManager.
    /// </summary>
    /// <param name="e">The event to pass on.</param>
    private void OnEvent(Event e)
    {
        gameManager.ProcessEvent(e);
    }

    /// <summary>
    /// Passes a Game domain query to SaffronPrimeGameManager, which answers it.
    /// </summary>
    /// <param name="query">The query to pass on.</param>
    private void OnQuery(IQuery query)
    {
        gameManager.ProcessQuery(query);
    }
}