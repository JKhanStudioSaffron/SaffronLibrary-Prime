using SaffronLibrary.Prime.Systems.Scheduler;

/// <summary>
/// Purpose:
/// Saffron Prime's scheduler flow controller, replacing the Prime default so the project's own scheduler manager is used.
///
/// Responsibilities:
/// - Swap in SaffronPrimeSchedulerManager before the base registers it with the update system.
///
/// Usage:
/// - Set it with SetPrimeSystems in SaffronPrimeInitializationManager.RegisterSystems, replacing the default SchedulerFlowController.
/// </summary>
public class SaffronPrimeSchedulerFlowController : SchedulerFlowController
{
    /// <summary>
    /// Assigns Saffron Prime's scheduler manager, then runs the base initialization that registers it for update ticks.
    /// </summary>
    public override void Init()
    {
        schedulerManager = new SaffronPrimeSchedulerManager();

        base.Init();
    }
}