using UnityEngine;

using SaffronLibrary.Prime.Systems.Audio;
using SaffronLibrary.Prime.Systems.Contracts.Interfaces;

/// <summary>
/// Purpose:
/// Saffron Prime's audio clip registry, giving code named access to every sound the game plays.
///
/// Responsibilities:
/// - Hold the Hit and Miss clip definitions.
/// - Expose them as definitions, so code never refers to a sound by its name as text.
///
/// Usage:
/// - Create the asset in a Resources folder, keeping its name AudioClipDataRegistry, since the audio system loads it by that name.
/// - Assign the Hit and Miss clip definitions in the Inspector.
/// - Access it through ProjectInstance.
/// </summary>
[CreateAssetMenu(fileName = AudioConstants.AudioClipDataRegistry, menuName = AudioConstants.AudioClipDataRegistryMenuPath)]
public class SaffronPrimeAudioClipDataRegistry : AudioClipDataRegistry
{
    /// <summary>
    /// The sound played when a target is tapped. Assigned in the Inspector.
    /// </summary>
    [SerializeField] private AudioClipDefinition hit;

    /// <summary>
    /// The sound played when the background is tapped. Assigned in the Inspector.
    /// </summary>
    [SerializeField] private AudioClipDefinition miss;

    /// <summary>
    /// The Hit clip definition.
    /// </summary>
    public AudioClipDefinition Hit => hit;

    /// <summary>
    /// The Miss clip definition.
    /// </summary>
    public AudioClipDefinition Miss => miss;

    /// <summary>
    /// The registry asset, cast to Saffron Prime's registry type. Null if no registry asset is in Resources.
    /// </summary>
    public static SaffronPrimeAudioClipDataRegistry ProjectInstance => Instance as SaffronPrimeAudioClipDataRegistry;
}