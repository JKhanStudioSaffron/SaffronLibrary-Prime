using SaffronLibrary.Prime.Systems.Audio;
using SaffronLibrary.Prime.Systems.Events;

public class SaffronPrimeAudioManager : AudioManager
{
    protected override string GetCurrentLanguage()
    {
        return "en";
    }

    protected override VolumeMix GetVolumePreset()
    {
        return new VolumeMix(0f, 0f, 0f);
    }

    protected override VolumeMix GetDefaultVolumePreset()
    {
        return new VolumeMix(0f, 0f, 0f);
    }

    protected override void HandleButtonClicked(Event e)
    {
    }

    protected override void HandleApplyButtonClicked()
    {
    }

    protected override void HandlePageOpened(Event e)
    {
    }
}