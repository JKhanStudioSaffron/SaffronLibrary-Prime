using UnityEngine;

using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Application;
using SaffronLibrary.Prime.Systems.Bus.Events;
using SaffronLibrary.Prime.Systems.Bus.Signals;

/// <summary>
/// Purpose:
/// Base for Saffron Prime's panel coordinators, holding the wiring every panel coordinator shares.
///
/// Responsibilities:
/// - Hold the coordinator's panel UI manager, assigned in the Inspector.
/// - Show the panel once the Game is ready.
/// - Subscribe to the panel's event domain, pass its events to the subclass, and unsubscribe when destroyed.
///
/// Usage:
/// - Extend it once per panel, with that panel's UI manager type. Return the domain the panel listens to from EventDomain, and handle its events in OnEvent.
/// - Override OnGameReady to set the panel's starting value, then call the base to show it.
/// - Add the subclass to the same GameObject as its panel's UI manager, and assign that component to its UI Manager field.
/// </summary>
/// <typeparam name="TUIManager">The type of panel UI manager this coordinator updates.</typeparam>
public abstract class PanelCoordinator<TUIManager> : MonoBehaviour where TUIManager : PanelUIManager
{
    /// <summary>
    /// The panel this coordinator updates. Assigned in the Inspector.
    /// </summary>
    [SerializeField] protected TUIManager uiManager;

    /// <summary>
    /// The active EventBus, resolved from the service locator on each access.
    /// Used to subscribe to the panel's event domain.
    /// </summary>
    private EventBus eventBus => ServiceLocator.GetBusRegistry().EventBus;

    /// <summary>
    /// The active SignalBus, resolved from the service locator on each access.
    /// Used to run OnGameReady once the Game is ready.
    /// </summary>
    private SignalBus signalBus => ServiceLocator.GetBusRegistry().SignalBus;

    /// <summary>
    /// The domain whose events this panel listens to. Implemented by each subclass.
    /// </summary>
    protected abstract Domain EventDomain { get; }

    /// <summary>
    /// Waits for GameSystemReady, and subscribes to the panel's event domain.
    /// Runs in Awake rather than Start, so it subscribes before the InitializationManager's Start raises the Game's first messages.
    /// </summary>
    private void Awake()
    {
        signalBus.WhenRaised(GameSignals.GameSystemReady, OnGameReady);

        eventBus.Register(EventDomain, OnEvent);
    }

    /// <summary>
    /// Unsubscribes from the panel's event domain, so the bus stops calling a destroyed coordinator.
    /// </summary>
    private void OnDestroy()
    {
        eventBus.Unsubscribe(EventDomain, OnEvent);
    }

    /// <summary>
    /// Runs once the Game is ready, and shows the panel.
    /// Subclasses override it to set the panel's starting value, then call the base.
    /// </summary>
    protected virtual void OnGameReady()
    {
        uiManager.Show();
    }

    /// <summary>
    /// Handles an event from the panel's event domain. Implemented by each subclass.
    /// </summary>
    /// <param name="e">The event to handle.</param>
    protected abstract void OnEvent(SaffronLibrary.Prime.Systems.Events.Event e);
}