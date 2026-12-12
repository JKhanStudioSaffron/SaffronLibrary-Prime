using UnityEngine;

public class TimerPanelCoordinator : MonoBehaviour
{
    [SerializeField] private TimerPanelUIManager uiManager;

    private readonly TimerPanelLogicManager logicManager = new TimerPanelLogicManager();
}
