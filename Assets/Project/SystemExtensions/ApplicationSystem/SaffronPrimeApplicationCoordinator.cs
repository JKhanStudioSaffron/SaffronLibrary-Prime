using UnityEngine;

using SaffronLibrary.Prime.Systems.Application;
using SaffronLibrary.Prime.Systems.Application.Interfaces;

/// <summary>
/// Purpose:
/// Saffron Prime's application coordinator, the game's startup hook once every system is ready.
///
/// Responsibilities:
/// - Run the game's own startup code in InitializeApplication, after the SystemsReady signal is raised.
/// - Provide no platform modules, lifecycle handler or lifecycle adapter, since the game doesn't need them.
///
/// Usage:
/// - Add it to a GameObject in the first scene. It registers itself, so it doesn't go in RegisterSystems.
/// - Only one is kept, and it persists across scenes.
/// </summary>
public class SaffronPrimeApplicationCoordinator : ApplicationCoordinator
{
    /// <summary>
    /// Registers no platform modules, since the game has none.
    /// </summary>
    protected override void RegisterPlatformModules()
    {
    }

    /// <summary>
    /// Returns no lifecycle handler, since the game doesn't react to focus changes or quitting.
    /// </summary>
    protected override IApplicationLifecycleHandler CreateLifecycleHandler()
    {
        return null;
    }

    /// <summary>
    /// Returns no lifecycle adapter, since there is no lifecycle handler to forward to.
    /// </summary>
    protected override IApplicationLifecycleAdapter CreateLifecycleAdapter()
    {
        return null;
    }

    /// <summary>
    /// Runs the base application initialization, then logs that the application has started.
    /// Called once the SystemsReady signal is raised.
    /// </summary>
    public override void InitializeApplication()
    {
        base.InitializeApplication();

        Debug.Log("[SaffronPrimeApplicationCoordinator] Application started.");
    }
}