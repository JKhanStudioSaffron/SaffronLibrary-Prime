using UnityEngine;

using SaffronLibrary.Prime.Systems.Audio;
using SaffronLibrary.Prime.Systems.Contracts.Interfaces;

[CreateAssetMenu(fileName = AudioConstants.AudioClipDataRegistry, menuName = AudioConstants.AudioClipDataRegistryMenuPath)]
public class SaffronPrimeAudioClipDataRegistry : AudioClipDataRegistry
{
    [SerializeField] private AudioClipDefinition hit;
    [SerializeField] private AudioClipDefinition miss;

    public IDefinition Hit => hit;
    public IDefinition Miss => miss;

    public static SaffronPrimeAudioClipDataRegistry ProjectInstance => Instance as SaffronPrimeAudioClipDataRegistry;
}