using SaffronLibrary.Prime.Systems.Flow;
using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Application;
using SaffronLibrary.Prime.Systems.Bus.Events;
using SaffronLibrary.Prime.Systems.Bus.Signals;
using SaffronLibrary.Prime.Systems.Signals;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;
using SaffronLibrary.Prime.Systems.Events;

public class SaffronPrimeGameFlowController : FlowController
{
    protected override Domain Domain => Domain.Game;

    private EventBus eventBus => ServiceLocator.GetBusRegistry().EventBus;
    private SignalBus signalBus => ServiceLocator.GetBusRegistry().SignalBus;

    private readonly SaffronPrimeGameManager gameManager = new SaffronPrimeGameManager();

    public override void Init()
    {
        base.Init();

        eventBus.Register(Domain.UI, OnEvent);

        signalBus.WhenRaised(SaffronLibrarySignals.SystemsReady, gameManager.OnSystemsReady);
    }

    protected override void HandleCommand(ICommand cmd)
    {
        gameManager.OnCommand(cmd);
    }

    private void OnEvent(Event e)
    {
        gameManager.ProcessEvent(e);
    }
}