using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class BuildingActionButtonUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMeshPro;
    [SerializeField] private Button button;
    [SerializeField] private GameObject selectedVisual;
    private BuildingBaseAction buildingBaseAction;

    public void SetBuildingBaseAction(BuildingBaseAction buildingBaseAction)
    {
        textMeshPro.text = buildingBaseAction.GetUnitBuildingActionName().ToUpper();
        button.onClick.AddListener(() => { UnitBuildingActionSystem.Instance.SetBuildingBaseAction(buildingBaseAction); });
        this.buildingBaseAction = buildingBaseAction;
    }

    public void UpdateVisual()
    {
        BuildingBaseAction selectedBuildingBaseAction = UnitBuildingActionSystem.Instance.GetBuildingBaseAction();
        selectedVisual.SetActive(buildingBaseAction == selectedBuildingBaseAction);
    }
}
