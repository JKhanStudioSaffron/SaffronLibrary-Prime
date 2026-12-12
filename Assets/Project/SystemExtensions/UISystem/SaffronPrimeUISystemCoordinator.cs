using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Saffron Prime's UI coordinator, deciding what events from other domains mean for the UI.
///
/// Responsibilities:
/// - Turn input events into UI events, through the base UISystemCoordinator.
/// - Provide the UISystemLogicManager that validates input positions.
///
/// Usage:
/// - Provided by SaffronPrimeUIFlowController, which passes it every event the UI receives.
/// - Override ProcessEvent and call the base to handle events from other domains, when the game needs it.
/// </summary>
public class SaffronPrimeUISystemCoordinator : UISystemCoordinator
{
    /// <summary>
    /// The logic manager that validates input positions before they are raised as UI events.
    /// </summary>
    protected override UISystemLogicManager logicManager { get; } = new UISystemLogicManager();
}