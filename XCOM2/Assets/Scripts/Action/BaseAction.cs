using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseAction : MonoBehaviour
{
    protected Unit unit;
    protected bool isActive;
    protected Action onActionCompleted;

    public static event EventHandler OnAnyActionStarted;
    public static event EventHandler OnAnyActionCompleted;
    protected virtual void Awake()
    {
        unit = GetComponent<Unit>();
    }

    public abstract string GetActionName();

    public abstract void TakeAction(GridPosition gridPosition, Action onActionCompleted);

    public virtual bool isValidGridPosition(GridPosition gridPosition)
    {
        List<GridPosition> validGridPositionsList = GetValidGridPositionList();
        return validGridPositionsList.Contains(gridPosition);
    }

    public abstract List<GridPosition> GetValidGridPositionList();

    public virtual int GetActionPointCost()
    {
        return 1;
    }
    
    protected void ActionStart(Action onActionCompleted)
    {
        isActive = true;
        this.onActionCompleted = onActionCompleted;

        OnAnyActionStarted?.Invoke(this,EventArgs.Empty);
    }

    protected void ActionCompleted()
    {
        isActive = false;
        onActionCompleted();

        OnAnyActionCompleted?.Invoke(this,EventArgs.Empty);
    }

    public Unit GetUnit()
    {
        return unit;
    }

    public EnemyAIAction GetBsetEnemyAIAction()
    {
        List<EnemyAIAction> enemyAIActionList = new List<EnemyAIAction>();
        List<GridPosition> validGridPositionsList = GetValidGridPositionList();
        foreach(GridPosition gridPosition in validGridPositionsList)
        {
            EnemyAIAction enemyAction = GetEnemyAIAction(gridPosition);
            enemyAIActionList.Add(enemyAction);
        }

        if(enemyAIActionList.Count > 0)
        {
            enemyAIActionList.Sort((EnemyAIAction a,EnemyAIAction b)=> b.actionValue-a.actionValue);
            if (enemyAIActionList[0].actionValue > 0)
            {
                return enemyAIActionList[0];
            }
            return null;
        }
        else
        {
            return null;
        }
    }

    public abstract EnemyAIAction GetEnemyAIAction(GridPosition gridPosition);
}
