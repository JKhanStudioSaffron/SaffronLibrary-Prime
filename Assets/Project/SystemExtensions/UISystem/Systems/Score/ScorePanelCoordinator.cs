using UnityEngine;

public class ScorePanelCoordinator : MonoBehaviour
{
    [SerializeField] private ScorePanelUIManager uiManager;

    private readonly ScorePanelLogicManager logicManager = new ScorePanelLogicManager();
}
