using UnityEngine;

using SaffronLibrary.Prime.Systems.Input.Interfaces;

public class BackgroundInteractable : MonoBehaviour, IInteractable
{
    public void OnInteraction()
    {
        Debug.Log("[BackgroundInteractable] Background tapped.");
    }
}