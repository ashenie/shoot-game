using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BuildingBaseAction : MonoBehaviour
{
    protected UnitBuilding unitBuilding;
    protected bool isActive;
    protected Action onBuildingActionCompleted;

    public static event EventHandler OnAnyBuildingActionStarted;
    public static event EventHandler OnAnyBuildingActionCompleted;

    protected virtual void Awake()
    {
        unitBuilding = GetComponent<UnitBuilding>();
    }

    public abstract string GetUnitBuildingActionName();

    public UnitBuilding GetUnitBuilding()
    {
        return unitBuilding;
    }

    protected void BuildingActionStart(Action onBuildingActionCompleted)
    {
        isActive = true;
        this.onBuildingActionCompleted = onBuildingActionCompleted;

        OnAnyBuildingActionStarted?.Invoke(this, EventArgs.Empty);
    }

    protected void BuildingActionCompleted()
    {
        isActive = false;
        onBuildingActionCompleted();

        OnAnyBuildingActionCompleted?.Invoke(this, EventArgs.Empty);
    }

    public abstract void TakeBuildingAction(GridPosition gridPosition, Action onBuildingActionCompleted);

    public virtual bool isValidGridPosition(GridPosition gridPosition)
    {
        List<GridPosition> validGridPositionsList = GetValidGridPositionList();
        return validGridPositionsList.Contains(gridPosition);
    }

    public abstract List<GridPosition> GetValidGridPositionList();

    public abstract int GetBuildingActionPointCost();
    

}
