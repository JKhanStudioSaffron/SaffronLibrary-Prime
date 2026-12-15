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
/// - Give subclasses the event bus, so each can subscribe to the events its panel needs.
///
/// Usage:
/// - Extend it once per panel, with that panel's UI manager type.
/// - Override Awake to subscribe to the panel's events, calling the base first, and unsubscribe them in OnDestroy.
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
    /// Used by subclasses to subscribe to their panel's events.
    /// </summary>
    protected EventBus eventBus => ServiceLocator.GetBusRegistry().EventBus;

    /// <summary>
    /// The active SignalBus, resolved from the service locator on each access.
    /// Used to run OnGameReady once the Game is ready.
    /// </summary>
    private SignalBus signalBus => ServiceLocator.GetBusRegistry().SignalBus;

    /// <summary>
    /// Waits for GameSystemReady. Subclasses override it to subscribe to their panel's events, calling the base first.
    /// Runs in Awake rather than Start, so panels subscribe before the InitializationManager's Start raises the Game's first messages.
    /// </summary>
    protected virtual void Awake()
    {
        signalBus.WhenRaised(GameSignals.GameSystemReady, OnGameReady);
    }

    /// <summary>
    /// Runs once the Game is ready, and shows the panel.
    /// Subclasses override it to set the panel's starting value, then call the base.
    /// </summary>
    protected virtual void OnGameReady()
    {
        uiManager.Show();
    }
}