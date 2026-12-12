using UnityEngine;

using TMPro;

using SaffronLibrary.Prime.Systems.UI;

public abstract class PanelUIManager : UIRoot
{
    [SerializeField] private GameObject content;
    [SerializeField] private TMP_Text displayText;

    public void Show()
    {
        content.SetActive(true);
    }

    public void Hide()
    {
        content.SetActive(false);
    }

    public void SetText(string text)
    {
        displayText.text = text;
    }
}