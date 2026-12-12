using UnityEngine;

using TMPro;

using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Base for Saffron Prime's panels that show a single value, such as the score, the time left or the final score.
///
/// Responsibilities:
/// - Show and hide the panel through its CanvasGroup, including whether it blocks taps.
/// - Display the text it is given. Working out and formatting the value is left to the caller.
///
/// Usage:
/// - Extend it for each panel, and implement RegistrationKey.
/// - Assign the panel's CanvasGroup and display text in the Inspector. Keep every GameObject active,
///   since the CanvasGroup does the hiding and UIRoot registers in Start.
/// </summary>
public abstract class PanelUIManager : UIRoot
{
    /// <summary>
    /// The CanvasGroup that shows and hides the panel. Starts hidden, with alpha 0 and no interaction or raycasts.
    /// </summary>
    [SerializeField] private CanvasGroup canvasGroup;

    /// <summary>
    /// The text that displays the panel's value.
    /// </summary>
    [SerializeField] private TMP_Text displayText;

    /// <summary>
    /// Shows the panel, and lets it receive and block taps.
    /// </summary>
    public void Show()
    {
        SetVisibility(true);
    }

    /// <summary>
    /// Hides the panel, and lets taps pass through it.
    /// </summary>
    public void Hide()
    {
        SetVisibility(false);
    }

    /// <summary>
    /// Sets the panel's alpha, interaction and raycast blocking together, so they never get out of step.
    /// </summary>
    /// <param name="isVisible">True to show the panel, false to hide it.</param>
    private void SetVisibility(bool isVisible)
    {
        if (isVisible)
        {
            canvasGroup.alpha = 1f;
        }
        else
        {
            canvasGroup.alpha = 0f;
        }

        canvasGroup.interactable = isVisible;
        canvasGroup.blocksRaycasts = isVisible;
    }

    /// <summary>
    /// Displays the given text as the panel's value.
    /// </summary>
    /// <param name="text">The text to display, already formatted.</param>
    public void SetText(string text)
    {
        displayText.text = text;
    }
}