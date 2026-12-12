using UnityEngine;

/// <summary>
/// Purpose:
/// Coordinates the timer panel, tying its logic and its display together so neither does both jobs.
///
/// Responsibilities:
/// - Receive the messages that affect the timer panel, such as the round starting and the Scheduler's countdown ticks.
/// - Ask TimerPanelLogicManager for the time to show, then update TimerPanelUIManager with it.
///
/// Usage:
/// - Add it to the same GameObject as TimerPanelUIManager, and assign that component to its UI Manager field.
/// - Subscribes to its messages itself, so it isn't registered with any flow controller.
/// </summary>
public class TimerPanelCoordinator : MonoBehaviour
{
    /// <summary>
    /// The timer panel this coordinator updates. Assigned in the Inspector.
    /// </summary>
    [SerializeField] private TimerPanelUIManager uiManager;

    /// <summary>
    /// Holds the timer panel's logic, created with this coordinator.
    /// </summary>
    private readonly TimerPanelLogicManager logicManager = new TimerPanelLogicManager();
}