using UnityEngine;

using SaffronLibrary.Prime.Systems.Application;
using SaffronLibrary.Prime.Systems.Application.Interfaces;

public class SaffronPrimeApplicationCoordinator : ApplicationCoordinator
{
    protected override void RegisterPlatformModules()
    {
    }

    protected override IApplicationLifecycleHandler CreateLifecycleHandler()
    {
        return null;
    }

    protected override IApplicationLifecycleAdapter CreateLifecycleAdapter()
    {
        return null;
    }

    public override void InitializeApplication()
    {
        base.InitializeApplication();

        Debug.Log("[SaffronPrimeApplicationCoordinator] Application started.");
    }
}