using SaffronLibrary.Prime.Systems.Scheduler;

public class SaffronPrimeSchedulerFlowController : SchedulerFlowController
{
    public override void Init()
    {
        schedulerManager = new SaffronPrimeSchedulerManager();

        base.Init();
    }
}