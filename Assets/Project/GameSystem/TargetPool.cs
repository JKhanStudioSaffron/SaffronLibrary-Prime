using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// Purpose:
/// Saffron Prime's target pool, the Game's view of the targets on screen.
///
/// Responsibilities:
/// - Hold the target prefab, and act as the container the targets are created under.
/// - Register itself with the Game system in Awake, so SaffronPrimeGameManager has it before SystemsReady is raised.
/// - Create the pool's targets once, hidden, each with an ID matching its position in the pool.
/// - Spawn a hidden target at a random position inside its area, when one is free.
/// - Hide a target by its ID, freeing it to spawn again.
/// - Hide every target at once, when a round ends.
///
/// Usage:
/// - Add it to the Targets GameObject under the Canvas, and assign the target prefab and pool size in the Inspector.
/// - Registers itself, so nothing else needs a reference to it.
/// </summary>
public class TargetPool : MonoBehaviour
{
    /// <summary>
    /// The prefab every target is created from. Assigned in the Inspector.
    /// </summary>
    [SerializeField] private TargetInteractable targetPrefab;

    /// <summary>
    /// How many targets the pool creates, and so the most that can be on screen at once. Set in the Inspector.
    /// </summary>
    [SerializeField] private int poolSize = 10;

    /// <summary>
    /// Every target the pool created, in ID order, so a target's ID is its position in the list.
    /// </summary>
    private readonly List<TargetInteractable> targets = new List<TargetInteractable>();

    /// <summary>
    /// This GameObject's RectTransform, whose rect is the area targets spawn inside.
    /// </summary>
    private RectTransform area => (RectTransform)transform;

    /// <summary>
    /// Registers this pool with the Game system with a Register command, carrying itself.
    /// Runs in Awake, after SaffronPrimeInitializationManager has created the buses, since its execution order runs it first.
    /// The command is queued until the Game flow controller is ready, so the pool is registered before SystemsReady is raised.
    /// </summary>
    private void Awake()
    {
        GameCommandMessageBuilder.Create(GameCommandVerb.Register, GameSubjects.Pool)
            .AddParam(GameKeys.TargetPool, this)
            .BuildMessage()
            .Send();
    }

    /// <summary>
    /// Creates the pool's targets under this GameObject, hidden, each given its ID and named after it.
    /// Called once by SaffronPrimeGameManager when the game initializes.
    /// </summary>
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

    /// <summary>
    /// Hides every target, freeing them all to be spawned again. The targets stay in the pool.
    /// </summary>
    public void HideTargets()
    {
        foreach (var target in targets)
            target.gameObject.SetActive(false);
    }

    /// <summary>
    /// Shows a hidden target at a random position inside the area. Does nothing if every target is already showing.
    /// Called by the Scheduler's spawn job, every SpawnInterval seconds.
    /// </summary>
    public void SpawnTarget()
    {
        var target = FindHiddenTarget();

        if (target != null)
            ShowTargetAtRandomPosition(target);
    }

    /// <summary>
    /// Returns the first hidden target, or null if every target is showing.
    /// A target's active state is the only record of whether it's free.
    /// </summary>
    /// <returns>A hidden target, or null.</returns>
    private TargetInteractable FindHiddenTarget()
    {
        foreach (var target in targets)
        {
            var isHidden = target.gameObject.activeSelf == false;

            if (isHidden)
                return target;
        }

        return null;
    }

    /// <summary>
    /// Moves the target to a random position inside the area, then shows it.
    /// </summary>
    /// <param name="target">The hidden target to show.</param>
    private void ShowTargetAtRandomPosition(TargetInteractable target)
    {
        var targetRect = (RectTransform)target.transform;

        targetRect.localPosition = GetRandomPosition(targetRect);
        target.gameObject.SetActive(true);
    }

    /// <summary>
    /// Returns a random local position inside the area, kept half the target's size away from each edge,
    /// so the whole target stays inside. Assumes the target's pivot is at its centre.
    /// </summary>
    /// <param name="targetRect">The target being placed, used for its size.</param>
    /// <returns>A local position for the target.</returns>
    private Vector2 GetRandomPosition(RectTransform targetRect)
    {
        var bounds = area.rect;
        var halfSize = targetRect.rect.size / 2f;

        var x = Random.Range(bounds.xMin + halfSize.x, bounds.xMax - halfSize.x);
        var y = Random.Range(bounds.yMin + halfSize.y, bounds.yMax - halfSize.y);

        return new Vector2(x, y);
    }

    /// <summary>
    /// Hides the target with the given ID, which frees it to be spawned again.
    /// Called by SaffronPrimeGameManager when the target is tapped.
    /// </summary>
    /// <param name="id">The target's ID, its position in the pool.</param>
    public void HideTarget(int id)
    {
        targets[id].gameObject.SetActive(false);
    }
}