using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UnitBuildingActionSystemUI : MonoBehaviour
{
    [SerializeField] private Transform buildingActionButtonUIPrefab;
    [SerializeField] private Transform buildingActionButtonContainerTransform;
    [SerializeField] private TextMeshProUGUI buildingActionPointsText;

    private List<BuildingActionButtonUI> buildingActionButtonUIList;

    private void Awake()
    {
        buildingActionButtonUIList = new List<BuildingActionButtonUI>();
    }

    private void Start()
    {
        UnitBuildingActionSystem.Instance.OnSelectedUnitBuildingChanged += UnitBuildingActionSystem_OnSelectedUnitBuildingChanged;
        UnitBuildingActionSystem.Instance.OnSelectedUnitBuildingActionChanged += UnitBuildingActionSystem_OnSelectedUnitBuildingActionChanged;
        UnitBuildingActionSystem.Instance.OnBuildingActionStart += UnitBuildingActionSystem_OnBuildingActionStart;
        UpdateButtonSelectedVisual();
        CreateUnitBuildingActionButtons();
        UpdateBuildingPoints();
    }

    

    private void CreateUnitBuildingActionButtons()
    {
        foreach (Transform buttonTransform in buildingActionButtonContainerTransform)
        {
            Destroy(buttonTransform.gameObject);
        }
        buildingActionButtonUIList.Clear();

        UnitBuilding selectedUnitBuilding = UnitBuildingActionSystem.Instance.GetSelectedUnitBuilding();
        if (selectedUnitBuilding == null)
        {
            return;
        }
        foreach (BuildingBaseAction buildingBaseAction in selectedUnitBuilding.GetBaseActionArray())
        {
            Transform buildingActionButtonTransform = Instantiate(buildingActionButtonUIPrefab, buildingActionButtonContainerTransform);
            BuildingActionButtonUI buildingActionButtonUI = buildingActionButtonTransform.GetComponent<BuildingActionButtonUI>();
            buildingActionButtonUI.SetBuildingBaseAction(buildingBaseAction);
            buildingActionButtonUIList.Add(buildingActionButtonUI);
        }
    }

    private void UpdateButtonSelectedVisual()
    {
        foreach (BuildingActionButtonUI buildingActionButtonUI in buildingActionButtonUIList)
        {
            buildingActionButtonUI.UpdateVisual();
        }
    }

    private void UpdateBuildingPoints()
    {
        UnitBuilding selectedUnitBuilding = UnitBuildingActionSystem.Instance.GetSelectedUnitBuilding();
        if (selectedUnitBuilding == null)
        {
            buildingActionPointsText.enabled = false;
            return;
        }
        buildingActionPointsText.enabled = true;
        buildingActionPointsText.text = "Build Points: " + selectedUnitBuilding.GetBuildingPoints();
    }
    private void UnitBuildingActionSystem_OnSelectedUnitBuildingChanged(object sender, System.EventArgs e)
    {
        CreateUnitBuildingActionButtons();
        UpdateButtonSelectedVisual();
        UpdateBuildingPoints();
    }
    private void UnitBuildingActionSystem_OnSelectedUnitBuildingActionChanged(object sender, System.EventArgs e)
    {
        UpdateButtonSelectedVisual();
    }

    private void UnitBuildingActionSystem_OnBuildingActionStart(object sender, EventArgs e)
    {
        UpdateBuildingPoints();
    }

}
