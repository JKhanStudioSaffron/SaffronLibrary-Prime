using SaffronLibrary.Prime.Systems.Commands.Interfaces;
using SaffronLibrary.Prime.Systems.Queries;
using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Saffron Prime's results panel, the UI component that shows the final score when a round ends.
///
/// Responsibilities:
/// - Register with the UI system under its ResultsPanel registration key, so UI commands carrying that key reach it.
/// - Open its panel on a UI Open command, asking the Game for the final score and showing it.
/// - Close its panel on a UI Close command.
/// - Restart the game from its restart button, by hiding itself and asking the Game to start a new round.
///
/// Usage:
/// - Add it to a GameObject under the Canvas, and keep that GameObject active so it registers in Start.
/// - Assign its CanvasGroup and final score text in the Inspector, through PanelUIManager's fields.
/// - Add OnClick_Restart to the restart button's OnClick in the Inspector.
/// - Opened by the Game's request when a round ends, which the UI flow controller turns into an Open command.
/// - Needs no coordinator, since it only reads the score once when it opens and keeps no logic of its own.
/// </summary>
public class ResultsPanelUIManager : PanelUIManager, ICommandProcessor
{
    /// <summary>
    /// The key this panel registers under with the UI system, and the key UI commands use to reach it.
    /// </summary>
    public override string RegistrationKey => SaffronPrimeUIConstants.RegistrationKey.ResultsPanel;

    /// <summary>
    /// Handles a UI command passed on by the UI flow controller. Opens the panel on Open, closes it on Close,
    /// and ignores any other verb.
    /// </summary>
    /// <param name="cmd">The UI command to handle.</param>
    public void ProcessCommand(ICommand cmd)
    {
        var verb = (UICommandVerb)cmd.Verb;

        switch (verb)
        {
            case UICommandVerb.Open:
                Open();
                break;

            case UICommandVerb.Close:
                Hide();
                break;
        }
    }

    /// <summary>
    /// Asks the Game for the final score with a Get Score query, shows it as the panel's text, then shows the panel.
    /// </summary>
    private void Open()
    {
        var score = GameQueryMessageBuilder.Create(QueryVerb.Get, GameSubjects.Score)
            .BuildMessage()
            .AskFor(GameKeys.Score);

        SetText(score.ToString());
        Show();
    }

    /// <summary>
    /// Called by the restart button. Hides the panel, then sends a Game Restart command with subject Round,
    /// so the Game starts a new round.
    /// </summary>
    public void OnClick_Restart()
    {
        Hide();

        GameCommandMessageBuilder.Create(GameCommandVerb.Restart, GameSubjects.Round)
            .BuildMessage()
            .Send();
    }
}