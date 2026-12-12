using SaffronLibrary.Prime.Systems.Initialization;

/// <summary>
/// Purpose:
/// Acts as the composition root for Saffron Prime, choosing the flow controllers that take part in initialization.
///
/// Responsibilities:
/// - Set Saffron Prime's own Prime systems. UI and Audio, which have no default, and Scheduler, replacing the default.
///   Update, Application and Input use the defaults from the base InitializationManager.
/// - Attach the Game system as an add-on, initialized after the Prime systems.
///
/// Usage:
/// - Add it to a GameObject in the first scene.
/// - Every system is a flow controller that handles its own setup in Init.
/// </summary>
public class SaffronPrimeInitializationManager : InitializationManager
{
    /// <summary>
    /// Called by the base InitializationManager during Awake.
    /// Sets Saffron Prime's Prime systems and attaches its Game system. They are only chosen here;
    /// the base then registers and initializes them, Prime systems first.
    /// </summary>
    protected override void RegisterSystems()
    {
        SetPrimeSystems(
            new SaffronPrimeUIFlowController(),
            new SaffronPrimeAudioFlowController(),
            new SaffronPrimeSchedulerFlowController());

        AttachAddOnSystems(
            new SaffronPrimeGameFlowController());
    }
}