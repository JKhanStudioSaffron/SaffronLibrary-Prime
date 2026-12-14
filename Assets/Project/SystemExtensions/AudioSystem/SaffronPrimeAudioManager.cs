using SaffronLibrary.Prime.Systems.Audio;
using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Events;
using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Saffron Prime's audio manager, the project's AudioManager that plays the game's sounds.
///
/// Responsibilities:
/// - Provide the language key the base uses for localized clips.
/// - Provide the volumes applied to the mixer at startup, and in place of saved volumes, since the game saves none.
/// - Play the hit sound when a target is tapped, and the miss sound when the background is tapped.
///
/// Usage:
/// - Add it to a GameObject in the first scene, with an AudioMixerManager child assigned to its Audio Mixer field.
/// - Only one is kept, and it persists across scenes.
/// - Receives UI events from SaffronPrimeAudioFlowController.
/// </summary>
public class SaffronPrimeAudioManager : AudioManager
{
    /// <summary>
    /// Returns English, the game's only language.
    /// </summary>
    /// <returns>The language key "en".</returns>
    protected override string GetCurrentLanguage()
    {
        return "en";
    }

    /// <summary>
    /// Returns full volume on every channel, since the game saves no volume settings.
    /// </summary>
    /// <returns>A VolumeMix at 0 decibels for SFX, Music and Master.</returns>
    protected override VolumeMix GetVolumePreset()
    {
        return new VolumeMix(0f, 0f, 0f);
    }

    /// <summary>
    /// Returns full volume on every channel, applied to the mixer at startup.
    /// </summary>
    /// <returns>A VolumeMix at 0 decibels for SFX, Music and Master.</returns>
    protected override VolumeMix GetDefaultVolumePreset()
    {
        return new VolumeMix(0f, 0f, 0f);
    }

    /// <summary>
    /// Handles a UI event passed on by SaffronPrimeAudioFlowController, routed by its verb.
    /// Plays a tap sound on Clicked, and ignores anything else.
    /// </summary>
    /// <param name="e">The UI event to handle.</param>
    public void ProcessEvent(Event e)
    {
        var verb = (UIEventVerb)e.Verb;

        switch (verb)
        {
            case UIEventVerb.Clicked:
                PlayTapSound(e);
                break;
        }
    }

    /// <summary>
    /// Plays the sound for a tap, chosen by the event's tag. Plays the hit clip for a target and the miss clip
    /// for the background, and ignores anything else, such as untagged clicks.
    /// </summary>
    /// <param name="e">The Clicked event, carrying the tag.</param>
    private void PlayTapSound(Event e)
    {
        e.Params.TryGet(CoreParamKeys.Tag, out var tag);

        switch (tag)
        {
            case SaffronPrimeUIConstants.Tag.Target:
                AudioCommandFactory.PlayClip(SaffronPrimeAudioClipDataRegistry.ProjectInstance.Hit); //Replace with Protected base call
                break;

            case SaffronPrimeUIConstants.Tag.Background:
                AudioCommandFactory.PlayClip(SaffronPrimeAudioClipDataRegistry.ProjectInstance.Miss); //Replace with Protected base call
                break;
        }
    }
}