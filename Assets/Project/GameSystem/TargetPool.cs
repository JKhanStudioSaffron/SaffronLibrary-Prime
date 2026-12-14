using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Purpose:
/// Saffron Prime's target pool, the Game's view of the targets on screen.
///
/// Responsibilities:
/// - Hold the target prefab, and act as the container the targets are created under.
/// - Register itself with the Game system on Start, so SaffronPrimeGameManager can use it.
///
/// Usage:
/// - Add it to the Targets GameObject under the Canvas, and assign the target prefab in the Inspector.
/// - Registers itself, so nothing else needs a reference to it.
/// </summary>
public class TargetPool : MonoBehaviour
{
    /// <summary>
    /// The prefab every target is created from. Assigned in the Inspector.
    /// </summary>
    [SerializeField] private TargetInteractable targetPrefab;
    [SerializeField] private int poolSize = 10;

    private readonly List<TargetInteractable> targets = new List<TargetInteractable>();

    /// <summary>
    /// Registers this pool with the Game system with a Register command, carrying itself.
    /// Runs in Start rather than Awake, so the buses created by the InitializationManager already exist.
    /// </summary>
    private void Start()
    {
        GameCommandMessageBuilder.Create(GameCommandVerb.Register, GameSubjects.Pool)
            .AddParam(GameKeys.TargetPool, this)
            .BuildMessage()
            .Send();
    }

    public void CreateTargets()
    {
        for (int id = 0; id < poolSize; id++)
        {
            var target = Instantiate(targetPrefab, transform);

            target.name = $"Target {id}";
            target.SetId(id);
            target.gameObject.SetActive(false);

            targets.Add(target);
        }
    }
}