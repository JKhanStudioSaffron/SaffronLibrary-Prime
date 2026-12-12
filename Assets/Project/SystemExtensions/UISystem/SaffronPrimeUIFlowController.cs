using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Saffron Prime's UI domain flow controller, registering UI components and routing UI commands to them.
///
/// Responsibilities:
/// - Provide SaffronPrimeUISystemCoordinator, which turns input events into UI events.
/// - Register UI components and route UI commands to them, through the base UIFlowController.
///
/// Usage:
/// - Set it with SetPrimeSystems in SaffronPrimeInitializationManager.RegisterSystems, since UI has no default.
/// </summary>
public class SaffronPrimeUIFlowController : UIFlowController
{
    /// <summary>
    /// Saffron Prime's UI coordinator, which turns input events into UI events.
    /// </summary>
    protected override UISystemCoordinator coordinator { get; } = new SaffronPrimeUISystemCoordinator();
}