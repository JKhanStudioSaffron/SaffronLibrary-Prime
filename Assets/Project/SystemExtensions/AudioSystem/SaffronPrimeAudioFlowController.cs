using SaffronLibrary.Prime.Systems.Application;
using SaffronLibrary.Prime.Systems.Audio;
using SaffronLibrary.Prime.Systems.Bus.Events;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;
using SaffronLibrary.Prime.Systems.Events;
using SaffronLibrary.Prime.Systems.Contracts;

/// <summary>
/// Purpose:
/// Saffron Prime's Audio domain flow controller, connecting the buses to the project's AudioManager.
///
/// Responsibilities:
/// - Give the AudioManager Saffron Prime's audio tweener, which every playback goes through.
/// - Pass Audio domain commands to the AudioManager.
/// - Subscribe to UI events, such as target and background taps, and pass them to SaffronPrimeAudioManager.
///
/// Usage:
/// - Set it with SetPrimeSystems in SaffronPrimeInitializationManager.RegisterSystems, since Audio has no default.
/// - Needs SaffronPrimeAudioManager in the scene to play anything.
/// </summary>
public class SaffronPrimeAudioFlowController : AudioFlowController
{
    /// <summary>
    /// The event bus, used to subscribe to UI events.
    /// </summary>
    private EventBus eventBus => ServiceLocator.GetBusRegistry().EventBus;

    /// <summary>
    /// Runs the base initialization, which finds the AudioManager, then gives it Saffron Prime's audio tweener
    /// and subscribes to UI events.
    /// </summary>
    public override void Init()
    {
        base.Init();

        audioManager.SetAudioTweener(new SaffronPrimeAudioTweener());

        eventBus.Register(Domain.UI, OnEvent);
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
    /// Passes UI events to the AudioManager, if it's SaffronPrimeAudioManager, which plays the tap sounds.
    /// </summary>
    /// <param name="e">The UI event to pass on.</param>
    public void OnEvent(Event e)
    {
        if(audioManager is SaffronPrimeAudioManager projectAudioManager)
            projectAudioManager.ProcessEvent(e);
    }
}