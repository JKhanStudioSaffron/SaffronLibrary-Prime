using UnityEngine;

using SaffronLibrary.Prime.Systems.Commands.Interfaces;

/// <summary>
/// Purpose:
/// Holds Saffron Prime's game logic, as a plain C# class owned by SaffronPrimeGameFlowController.
///
/// Responsibilities:
/// - Own the score, round time, round state, the target pool and spawning.
/// - Handle the Game commands and UI events passed on by SaffronPrimeGameFlowController.
/// - Start the game once every system is ready.
///
/// Usage:
/// - Created by SaffronPrimeGameFlowController, which calls it for every Game command, UI event and the SystemsReady signal.
/// - Not a MonoBehaviour, so it isn't attached to a GameObject.
/// </summary>
public class SaffronPrimeGameManager
{
    /// <summary>
    /// Runs once the SystemsReady signal is raised, when every system has started.
    /// </summary>
    public void OnSystemsReady()
    {
        Debug.Log("[SaffronPrimeGameManager] Systems ready.");
    }

    /// <summary>
    /// Handles a Game domain command passed on by SaffronPrimeGameFlowController.
    /// </summary>
    /// <param name="cmd">The command to handle.</param>
    public void OnCommand(ICommand cmd)
    {
    }

    /// <summary>
    /// Handles a UI event passed on by SaffronPrimeGameFlowController, such as a target or background tap.
    /// </summary>
    /// <param name="e">The event to handle.</param>
    public void ProcessEvent(SaffronLibrary.Prime.Systems.Events.Event e)
    {
    }
}