using UnityEngine;

using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Application;
using SaffronLibrary.Prime.Systems.Bus.Events;
using SaffronLibrary.Prime.Systems.Bus.Signals;

public abstract class PanelCoordinator<TUIManager> : MonoBehaviour where TUIManager : PanelUIManager
{
    [SerializeField] protected TUIManager uiManager;

    private EventBus eventBus => ServiceLocator.GetBusRegistry().EventBus;
    private SignalBus signalBus => ServiceLocator.GetBusRegistry().SignalBus;

    protected abstract Domain EventDomain { get; }

    private void Awake()
    {
        signalBus.WhenRaised(GameSignals.GameSystemReady, OnGameReady);

        eventBus.Register(EventDomain, OnEvent);
    }

    private void OnDestroy()
    {
        eventBus.Unsubscribe(EventDomain, OnEvent);
    }

    protected virtual void OnGameReady()
    {
        uiManager.Show();
    }

    protected abstract void OnEvent(SaffronLibrary.Prime.Systems.Events.Event e);
}