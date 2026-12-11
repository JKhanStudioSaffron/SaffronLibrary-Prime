using SaffronLibrary.Prime.Systems.Audio;
using SaffronLibrary.Prime.Systems.Events;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;

public class SaffronPrimeAudioFlowController : AudioFlowController
{
    protected override void HandleCommand(ICommand cmd)
    {
        audioManager.HandleCommand(cmd);
    }

    public override void OnEvent(Event e)
    {
        if (audioManager != null)
            base.OnEvent(e);
    }
}