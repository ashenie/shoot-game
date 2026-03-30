using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitBuilding : MonoBehaviour
{
    [SerializeField] private bool isEnemy;

    private int buildingPoints;
    private GridPosition gridPosition;
    private BuildingBaseAction[] buildingBaseActionArray;

    private void Awake()
    {
        buildingPoints = 20;
        buildingBaseActionArray = GetComponentsInChildren<BuildingBaseAction>();
    }

    private void Start()
    {
        gridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        LevelGrid.Instance.AddBuildingAtGridPosition(this, gridPosition);
        Pathfinding.Instance.SetIsWalkableGridPosition(gridPosition, false);
        WarOfFogManager.Instance.UnitBuildingShowFog(this, gridPosition);
    }




    public bool GetIsEnemy()
    {
        return isEnemy;
    }

    public int GetBuildingPoints()
    {
        return buildingPoints;
    }

    public bool CanSpendBuildingPoint(BuildingBaseAction buildingBaseAction)
    {

        return buildingPoints >= buildingBaseAction.GetBuildingActionPointCost();
    }

    public void ChangeBuildingPoints(int additionalPoints)
    {
        buildingPoints += additionalPoints;
        if(buildingPoints <= 0)
        {
            buildingPoints = 0;
        } 
    }

    public bool TrySpendBuildingPointToTakeBuildingAction(BuildingBaseAction buildingBaseAction)
    {
        if (CanSpendBuildingPoint((BuildingBaseAction)buildingBaseAction))
        {
            ChangeBuildingPoints(-buildingBaseAction.GetBuildingActionPointCost());
            return true;
        }
        else
        {
            return false;
        }
    }

    public GridPosition GetGridPosition()
    {
        return gridPosition;
    }

    public Vector3 GetWorldPosition()
    {
        return transform.position;
    }

    public BuildingBaseAction[] GetBaseActionArray()
    {
        return buildingBaseActionArray;
    }
    public T GetBuildingAction<T>() where T : BuildingBaseAction
    {
        foreach (BuildingBaseAction action in buildingBaseActionArray)
        {
            if (action is T)
            {
                return (T)action;
            }
        }
        return null;
    }





}
