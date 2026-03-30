using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class WarOfFogDebugObject : GridDebugObject
{
    

    [SerializeField] private MeshRenderer warOfFogMeshRender;
    [SerializeField] private TextMeshPro textMeshPro;
    [SerializeField] private Material initMaterial;
    [SerializeField] private Material showMaterial;
    [SerializeField] private Material hideMaterial;

    private WarOfFog warOfFog;
    private void Awake()
    {
        warOfFogMeshRender.material=initMaterial;
        WarOfFogManager.Instance.OnUnitFogShowing += WarOfFogManager_OnUnitFogShowing;
        WarOfFogManager.Instance.OnUnitFogLeaving += WarOfFogManager_OnUnitFogLeaving;
        WarOfFogManager.Instance.OnUnitBuildingFogBuilded += WarOfFogManager_OnUnitBuildingFogBuilded;
        WarOfFogManager.Instance.OnUnitBuildingFogDestroyed += WarOfFogManager_OnUnitBuildingFogDestroyed;
    }

    private void WarOfFogManager_OnUnitBuildingFogDestroyed(object sender, WarOfFogManager.OnUnitBuildingFogArgs e)
    {
        UnitBuilding unitBuilding = e.unitBuildingBuilded;
        if (warOfFog.IsUnitListEmpty() && warOfFog.IsUnitBuildingListEmpty())
        {
            warOfFogMeshRender.material = initMaterial;
        }
    }

    private void WarOfFogManager_OnUnitBuildingFogBuilded(object sender, WarOfFogManager.OnUnitBuildingFogArgs e)
    {
        UnitBuilding unitBuilding = e.unitBuildingBuilded;
        if (!unitBuilding.GetIsEnemy())
        {
            if (!warOfFog.IsUnitListEmpty() || !warOfFog.IsUnitBuildingListEmpty())
            {
                warOfFogMeshRender.material = showMaterial;
            }
        }
    }

    private void Start()
    {
        
    }

    protected override void Update()
    {
        //textMeshPro.text=warOfFog.ToString();
    }

    private void WarOfFogManager_OnUnitFogLeaving(object sender, WarOfFogManager.OnUnitFogMovingArgs e)
    {
        Unit unit = e.unitMoving;
        if (warOfFog.IsUnitListEmpty()&&warOfFog.IsUnitBuildingListEmpty())
        {
            warOfFogMeshRender.material = initMaterial;
        }
    }

    private void WarOfFogManager_OnUnitFogShowing(object sender, WarOfFogManager.OnUnitFogMovingArgs e)
    {
        Unit unit = e.unitMoving;
        if (!unit.IsEnemy())
        {
            if (!warOfFog.IsUnitListEmpty()||!warOfFog.IsUnitBuildingListEmpty())
            {
                warOfFogMeshRender.material = showMaterial;
            }
        }
        
        //if (!warOfFog.IsOurUnitListEmpty())
        //{
        //    warOfFogMeshRender.material = showMaterial;
        //}
    }

    public override void SetGridObject(object gridObject)
    {
        
        base.SetGridObject(gridObject);
        this.warOfFog = (WarOfFog)gridObject;
        
        
    }

}
