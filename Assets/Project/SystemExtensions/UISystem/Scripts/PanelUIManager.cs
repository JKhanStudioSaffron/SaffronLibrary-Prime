using UnityEngine;

using TMPro;

using SaffronLibrary.Prime.Systems.UI;

public abstract class PanelUIManager : UIRoot
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text displayText;

    public void Show()
    {
        SetVisibility(true);
    }

    public void Hide()
    {
        SetVisibility(false);
    }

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

    public void SetText(string text)
    {
        displayText.text = text;
    }
}