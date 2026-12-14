using SaffronLibrary.Prime.Systems.Contracts;
using SaffronLibrary.Prime.Systems.Events;

/// <summary>
/// Purpose:
/// Coordinates the score panel, tying its logic and its display together so neither does both jobs.
///
/// Responsibilities:
/// - Receive the messages that affect the score panel, such as the round starting and the score changing.
/// - Ask ScorePanelLogicManager for the value to show, then update ScorePanelUIManager with it.
///
/// Usage:
/// - Add it to the same GameObject as ScorePanelUIManager, and assign that component to its UI Manager field.
/// - Subscribes to its messages itself, so it isn't registered with any flow controller.
/// </summary>
public class ScorePanelCoordinator : PanelCoordinator<ScorePanelUIManager>
{
    private readonly ScorePanelLogicManager logicManager = new ScorePanelLogicManager();

    protected override Domain EventDomain => Domain.Game;

    protected override void OnGameReady()
    {
        uiManager.SetText(logicManager.GetScoreText());

        base.OnGameReady();
    }

    protected override void OnEvent(Event e)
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
        }
    }

    private void ShowScore(Event e)
    {
        if (e.Params.TryGet(GameKeys.Score, out var score))
        {
            logicManager.SetScore(score);

            uiManager.SetText(logicManager.GetScoreText());
        }
    }
}