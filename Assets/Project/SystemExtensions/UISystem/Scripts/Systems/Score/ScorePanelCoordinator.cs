using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Events;

/// <summary>
/// Purpose:
/// Coordinates the score panel, tying its logic and its display together so neither does both jobs.
///
/// Responsibilities:
/// - Show the score panel with its starting score once the Game is ready.
/// - Reset the shown score to 0 whenever a round starts, so a new round doesn't show the last round's score.
/// - Receive score updates from the Game, store them in ScorePanelLogicManager, and display its text on ScorePanelUIManager.
///
/// Usage:
/// - Add it to the same GameObject as ScorePanelUIManager, and assign that component to its UI Manager field.
/// - Subscribes to Game events itself in Awake, so it isn't registered with any flow controller.
/// </summary>
public class ScorePanelCoordinator : PanelCoordinator<ScorePanelUIManager>
{
    /// <summary>
    /// Holds the score shown on the panel and formats it as text, created with the coordinator.
    /// </summary>
    private readonly ScorePanelLogicManager logicManager = new ScorePanelLogicManager();

    /// <summary>
    /// Runs the base setup, then subscribes to Game events, where score updates and round starts are raised.
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        eventBus.Register(Domain.Game, OnEvent);
    }

    /// <summary>
    /// Displays the starting score, then shows the panel through the base.
    /// </summary>
    protected override void OnGameReady()
    {
        uiManager.SetText(logicManager.GetScoreText());

        base.OnGameReady();
    }

    /// <summary>
    /// Handles a Game event, routed by its verb and subject. Shows the new score on a score update,
    /// resets the score when a round starts, and ignores anything else.
    /// </summary>
    /// <param name="e">The Game event to handle.</param>
    private void OnEvent(Event e)
    {
        var verb = (GameEventVerb)e.Verb;
        e.Params.TryGet(GameKeys.Subject, out var subject);

        switch (verb)
        {
            case GameEventVerb.Updated:
                switch (subject)
                {
                    case GameSubjects.Score:
                        ShowScore(e);
                        break;
                }
                break;

            case GameEventVerb.Started:
                switch (subject)
                {
                    case GameSubjects.Round:
                        ResetScore();
                        break;
                }
                break;
        }
    }

    /// <summary>
    /// Resets the shown score to 0 and displays it, for the start of a round.
    /// </summary>
    private void ResetScore()
    {
        logicManager.Reset();

        uiManager.SetText(logicManager.GetScoreText());
    }

    /// <summary>
    /// Stores the score carried by a score update, and displays it. Does nothing if the event carries no score.
    /// </summary>
    /// <param name="e">The score update event, carrying the new score.</param>
    private void ShowScore(Event e)
    {
        if (e.Params.TryGet(GameKeys.Score, out var score))
        {
            logicManager.SetScore(score);

            uiManager.SetText(logicManager.GetScoreText());
        }
    }

    /// <summary>
    /// Unsubscribes from Game events when the panel is destroyed.
    /// </summary>
    private void OnDestroy()
    {
        eventBus.Unsubscribe(Domain.Game, OnEvent);
    }
}