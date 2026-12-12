using UnityEngine;

/// <summary>
/// Purpose:
/// Coordinates the score panel, tying its logic and its display together so neither does both jobs.
///
/// Responsibilities:
/// - Receive the messages that affect the score panel, such as the round starting and the score changing.
/// - Ask ScorePanelLogicManager for the value to show, then update ScorePanelUIManager with it.
///
/// Usage:
/// - Add it to the same GameObject as ScorePanelUIManager, and assign that component to its UI Manager field.
/// - Subscribes to its messages itself, so it isn't registered with any flow controller.
/// </summary>
public class ScorePanelCoordinator : MonoBehaviour
{
    /// <summary>
    /// The score panel this coordinator updates. Assigned in the Inspector.
    /// </summary>
    [SerializeField] private ScorePanelUIManager uiManager;

    /// <summary>
    /// Holds the score panel's logic, created with this coordinator.
    /// </summary>
    private readonly ScorePanelLogicManager logicManager = new ScorePanelLogicManager();
}