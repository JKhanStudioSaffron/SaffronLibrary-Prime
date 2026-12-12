using SaffronLibrary.Prime.Systems.Scheduler;

/// <summary>
/// Purpose:
/// Saffron Prime's scheduler manager, the project's own subclass of SchedulerManager.
///
/// Responsibilities:
/// - Run Saffron Prime's scheduled jobs, such as spawning targets and counting down the round, using the base behaviour as is.
///
/// Usage:
/// - Assigned by SaffronPrimeSchedulerFlowController in Init, before the base registers it with the update system.
/// - Add project-specific behaviour here, such as reacting to events, when the game needs it.
/// </summary>
public class SaffronPrimeSchedulerManager : SchedulerManager
{
}