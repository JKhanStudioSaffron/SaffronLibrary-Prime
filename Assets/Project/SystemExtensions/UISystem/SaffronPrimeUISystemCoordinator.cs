using SaffronLibrary.Prime.Systems.UI;

public class SaffronPrimeUISystemCoordinator : UISystemCoordinator
{
    protected override UISystemLogicManager logicManager { get; } = new UISystemLogicManager();
}