using UnityEngine;

using SaffronLibrary.Prime.Systems.UI;
using SaffronLibrary.Prime.Systems.Commands.Interfaces;

public class ResultsScreenUIManager : UIRoot, ICommandProcessor
{
    [SerializeField] private GameObject panel;

    public override string RegistrationKey => SaffronPrimeUIConstants.RegistrationKey.ResultsScreen;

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