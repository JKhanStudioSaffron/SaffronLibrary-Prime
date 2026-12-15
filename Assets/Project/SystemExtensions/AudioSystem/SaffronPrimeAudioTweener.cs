using System;

using UnityEngine;

using SaffronLibrary.Prime.Systems.Audio.Interfaces;

/// <summary>
/// Purpose:
/// Saffron Prime's audio tweener, the simplest one possible, setting volumes straight away with no fading.
///
/// Responsibilities:
/// - Set an AudioSource's volume to its target immediately, ignoring the fade duration.
/// - Call the completion callback straight after, so callers waiting on a fade carry on.
///
/// Usage:
/// - Given to the AudioManager by SaffronPrimeAudioFlowController in Init. Every playback goes through it.
/// - Replace it with a tweener that fades over time when the game needs fading.
/// </summary>
public class SaffronPrimeAudioTweener : IAudioTweener
{
    /// <summary>
    /// Sets the source's volume to the target straight away, then calls onComplete if one is given.
    /// The duration is ignored, since this tweener doesn't fade.
    /// </summary>
    /// <param name="source">The source whose volume is set.</param>
    /// <param name="targetVolume">The volume to set.</param>
    /// <param name="duration">Ignored.</param>
    /// <param name="onComplete">Called once the volume is set, if given.</param>
    public void FadeVolume(AudioSource source, float targetVolume, float duration, Action onComplete = null)
    {
        source.volume = targetVolume;

        if (onComplete != null)
            onComplete();
    }

    /// <summary>
    /// Does nothing, since this tweener's fades finish immediately and there is never one in progress to stop.
    /// </summary>
    /// <param name="source">The source whose fade would be stopped.</param>
    /// <returns>Always false, since there is never a fade to stop.</returns>
    public bool Kill(AudioSource source) => false;
}