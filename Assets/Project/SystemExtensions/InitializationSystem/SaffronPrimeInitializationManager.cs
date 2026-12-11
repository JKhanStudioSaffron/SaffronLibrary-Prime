using SaffronLibrary.Prime.Systems.Initialization;

public class SaffronPrimeInitializationManager : InitializationManager
{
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