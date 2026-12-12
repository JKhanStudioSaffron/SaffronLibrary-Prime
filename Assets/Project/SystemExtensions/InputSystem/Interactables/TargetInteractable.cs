using UnityEngine;

using SaffronLibrary.Prime.Systems.Input.Interfaces;

public class TargetInteractable : MonoBehaviour, IInteractable
{
    public int Id { get; private set; }

    public void SetId(int id)
    {
        Id = id;
    }

    public void OnInteraction()
    {
        Debug.Log($"[TargetInteractable] Target {Id} tapped.");
    }
}