using SaffronLibrary.Prime.Systems.UI;

public class SaffronPrimeUIFlowController : UIFlowController
{
    protected override UISystemCoordinator coordinator { get; } = new SaffronPrimeUISystemCoordinator();
}