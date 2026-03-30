using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitBuildingSelectedVisual : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    [SerializeField] UnitBuilding unitBuilding;
    // Start is called before the first frame update
    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void Start()
    {
        UpdateVisual();
        UnitBuildingActionSystem.Instance.OnSelectedUnitBuildingChanged += UnitBuildingActionSystem_OnSelectedUnitBuildingChanged;

    }


    // Update is called once per frame
    private void UnitBuildingActionSystem_OnSelectedUnitBuildingChanged(object sender, EventArgs empty)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (UnitBuildingActionSystem.Instance.GetSelectedUnitBuilding() == null)
        {
            meshRenderer.enabled = false;
        }
        if (UnitBuildingActionSystem.Instance.GetSelectedUnitBuilding() == unitBuilding)
        {
            meshRenderer.enabled = true;
        }
        else
        {
            meshRenderer.enabled = false;
        }
    }

    private void OnDestroy()
    {
        UnitBuildingActionSystem.Instance.OnSelectedUnitBuildingChanged -= UnitBuildingActionSystem_OnSelectedUnitBuildingChanged;
    }
}
