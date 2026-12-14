using UnityEngine;

public class TargetPool : MonoBehaviour
{
    [SerializeField] private TargetInteractable targetPrefab;

    private void Start()
    {
        GameCommandMessageBuilder.Create(GameCommandVerb.Register, GameSubjects.Pool)
            .AddParam(GameKeys.TargetPool, this)
            .BuildMessage()
            .Send();
    }
}