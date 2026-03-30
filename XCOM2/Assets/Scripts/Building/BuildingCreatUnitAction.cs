using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingCreatUnitAction : BuildingBaseAction
{
    private int createUnitCost=20;
    private int maxCreateDistance = 1;
    [SerializeField] Transform UnitPrefab;

    private void Update()
    {
        if (!isActive)
        {
            return;
        }

    }

    public override string GetUnitBuildingActionName()
    {
        return "Unit" + "\n" + createUnitCost;
    }

    public override void TakeBuildingAction(GridPosition gridPosition, Action onBuildingActionCompleted)
    {
        BuildingActionStart(onBuildingActionCompleted);
        GameObject.Instantiate(UnitPrefab,LevelGrid.Instance.GetWorldPosition(gridPosition),Quaternion.identity);
        BuildingActionCompleted();
    }

    public override List<GridPosition> GetValidGridPositionList()
    {
        List<GridPosition> validGridPositionsList = new List<GridPosition>();
        GridPosition currentGridPosition = unitBuilding.GetGridPosition();
        for (int x = -maxCreateDistance; x <= maxCreateDistance; x++)
        {
            for (int z = -maxCreateDistance; z <= maxCreateDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + currentGridPosition;
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }
                if (testGridPosition == currentGridPosition)
                {
                    continue;
                }
                if (LevelGrid.Instance.HasAnyUnitObjectOnGridPosition(testGridPosition))
                {
                    continue;
                }
                int testDistance = LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, currentGridPosition);
                if (testDistance > maxCreateDistance * GridSystemVisual.instance.GetHEXDISTANCE())
                {
                    continue;
                }

                
                validGridPositionsList.Add(testGridPosition);
            }
        }


        return validGridPositionsList;
    }

    public override int GetBuildingActionPointCost()
    {
        return createUnitCost;
    }
}
