using System;

using UnityEngine;

using SaffronLibrary.Prime.Systems.Audio.Interfaces;

public class SaffronPrimeAudioTweener : IAudioTweener
{
    public void FadeVolume(AudioSource source, float targetVolume, float duration, Action onComplete = null)
    {
        source.volume = targetVolume;

        if (onComplete != null)
            onComplete();
    }

    public void Kill(AudioSource source)
    {
    }
}