using UnityEngine;

using SaffronLibrary.Prime.Systems.UI;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;

/// <summary>
/// Purpose:
/// Saffron Prime's results panel, the UI component that shows the final score when a round ends.
///
/// Responsibilities:
/// - Register with the UI system under its ResultsPanel registration key, so UI commands carrying that key reach it.
/// - Open and close its panel on UI Open and Close commands.
///
/// Usage:
/// - Add it to the ResultsPanelUIManager GameObject under the Canvas, and keep that GameObject active so it registers in Start.
/// - Assign its inactive child panel to the Panel field. Hide the panel, never this GameObject.
/// - Needs no coordinator, since it only opens and closes its panel.
/// </summary>
public class ResultsPanelUIManager : UIRoot, ICommandProcessor
{
    /// <summary>
    /// The results panel shown and hidden by UI commands. Starts inactive.
    /// </summary>
    [SerializeField] private GameObject panel;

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
                panel.SetActive(true);
                break;

            case UICommandVerb.Close:
                panel.SetActive(false);
                break;
        }
    }
}