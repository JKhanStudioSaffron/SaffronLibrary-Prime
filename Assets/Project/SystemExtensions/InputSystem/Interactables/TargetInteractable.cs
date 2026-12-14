using UnityEngine;

using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Input.Interfaces;
using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Makes a target tappable, so InputManager can report taps on it.
///
/// Responsibilities:
/// - Hold the target's ID, set by the target pool, so the Game can tell which target was tapped.
/// - React when InputManager reports a tap on the target. Logs the tap for now.
///
/// Usage:
/// - Add it to the target prefab, on a UI Image with Raycast Target on.
/// - Keep targets out of the background's children, so a tap on a target never reaches the background too.
/// </summary>
public class TargetInteractable : MonoBehaviour, IInteractable
{
    /// <summary>
    /// The target's ID within the pool, unique among all targets.
    /// </summary>
    public int Id { get; private set; }

    /// <summary>
    /// Sets the target's ID. Called once by the target pool when it creates the target.
    /// </summary>
    /// <param name="id">The ID to give the target.</param>
    public void SetId(int id)
    {
        Id = id;
    }

    /// <summary>
    /// Called by InputManager when the target is tapped. Logs the tap with the target's ID.
    /// </summary>
    public void OnInteraction()
    {
        UIEventMessageBuilder.Create(UIEventVerb.Clicked, UISubjects.Image)
            .AddParam(CoreParamKeys.Tag, SaffronPrimeUIConstants.Tag.Target)
            .AddParam(CoreParamKeys.ID, Id)
            .BuildMessage()
            .Send();
    }
}