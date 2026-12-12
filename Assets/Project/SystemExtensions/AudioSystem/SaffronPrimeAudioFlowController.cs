using SaffronLibrary.Prime.Systems.Audio;
using SaffronLibrary.Prime.Systems.Events;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;

/// <summary>
/// Purpose:
/// Saffron Prime's Audio domain flow controller, connecting the buses to the project's AudioManager.
///
/// Responsibilities:
/// - Give the AudioManager Saffron Prime's audio tweener, which every playback goes through.
/// - Pass Audio domain commands to the AudioManager.
/// - Pass UI events, such as target and background taps, to the AudioManager, only once one exists in the scene.
///
/// Usage:
/// - Set it with SetPrimeSystems in SaffronPrimeInitializationManager.RegisterSystems, since Audio has no default.
/// - Needs the project's AudioManager in the scene to play anything.
/// </summary>
public class SaffronPrimeAudioFlowController : AudioFlowController
{
    /// <summary>
    /// Runs the base initialization, which finds the AudioManager and subscribes to UI events,
    /// then gives the AudioManager Saffron Prime's audio tweener.
    /// </summary>
    public override void Init()
    {
        base.Init();

        audioManager.SetAudioTweener(new SaffronPrimeAudioTweener());
    }

    /// <summary>
    /// Passes Audio domain commands to the AudioManager.
    /// </summary>
    /// <param name="cmd">The command to pass on.</param>
    protected override void HandleCommand(ICommand cmd)
    {
        audioManager.HandleCommand(cmd);
    }

    /// <summary>
    /// Passes an event to the AudioManager through the base, only when an AudioManager exists in the scene.
    /// </summary>
    /// <param name="e">The event to pass on.</param>
    public override void OnEvent(Event e)
    {
        if (audioManager != null)
            base.OnEvent(e);
    }
}