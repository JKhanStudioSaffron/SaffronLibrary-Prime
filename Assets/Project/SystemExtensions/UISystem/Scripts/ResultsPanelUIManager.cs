using SaffronLibrary.Prime.Systems.Commands.Interfaces;
using SaffronLibrary.Prime.Systems.Queries;
using SaffronLibrary.Prime.Systems.UI;

/// <summary>
/// Purpose:
/// Saffron Prime's results panel, the UI component that shows the final score when a round ends.
///
/// Responsibilities:
/// - Register with the UI system under its ResultsPanel registration key, so UI commands carrying that key reach it.
/// - Open and close its panel on UI Open and Close commands.
///
/// Usage:
/// - Add it to a GameObject under the Canvas, and keep that GameObject active so it registers in Start.
/// - Assign its CanvasGroup and final score text in the Inspector, through PanelUIManager's fields.
/// - Needs no coordinator, since it only opens and closes its panel.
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

    private void Open()
    {
        var score = GameQueryMessageBuilder.Create(QueryVerb.Get, GameSubjects.Score)
            .BuildMessage()
            .AskFor(GameKeys.Score);

        SetText(score.ToString());
        Show();
    }
}