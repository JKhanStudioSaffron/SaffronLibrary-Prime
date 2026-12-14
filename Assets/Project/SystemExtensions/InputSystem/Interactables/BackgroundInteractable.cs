using UnityEngine;

using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Input.Interfaces;
using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Makes the background tappable, so a tap that hits no target is still reported, as a miss.
///
/// Responsibilities:
/// - Raise a Clicked event tagged Background when InputManager reports a tap on the background.
///
/// Usage:
/// - Add it to a full-screen UI Image with Raycast Target on, drawn behind the targets.
/// - Never make targets its children, or a tap on a target would reach the background too.
/// </summary>
public class BackgroundInteractable : MonoBehaviour, IInteractable
{
    /// <summary>
    /// Called by InputManager when the background is tapped. Raises a UI Clicked event with subject Image,
    /// tagged Background, which the Audio system plays the miss sound for.
    /// </summary>
    public void OnInteraction()
    {
        UIEventMessageBuilder.Create(UIEventVerb.Clicked, UISubjects.Image)
            .AddParam(CoreParamKeys.Tag, SaffronPrimeUIConstants.Tag.Background)
            .BuildMessage()
            .Send();
    }
}