using UnityEngine;

using SaffronLibrary.Prime.Systems.Commands.Interfaces;

public class SaffronPrimeGameManager
{
    public void OnSystemsReady()
    {
        Debug.Log("[SaffronPrimeGameManager] Systems ready.");
    }

    public void OnCommand(ICommand cmd)
    {
    }

    public void ProcessEvent(SaffronLibrary.Prime.Systems.Events.Event e)
    {
    }
}