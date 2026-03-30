using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinAction : BaseAction
{

    private float totalSpinAmount;
    private void Update()
    {
        if (!isActive)
        {
            return;
        }
        float spinAmountAdd = 360f * Time.deltaTime;
        transform.eulerAngles += new Vector3(0, spinAmountAdd, 0);

        totalSpinAmount += spinAmountAdd;
        if (totalSpinAmount >= 360f)
        {
            ActionCompleted();
        }
    }


    public override void TakeAction(GridPosition gridPosition, Action onActionCompleted)
    {
        
        totalSpinAmount = 0f;
        ActionStart(onActionCompleted);
    }

    public override string GetActionName()
    {
        return "Spin";
    }

    public override List<GridPosition> GetValidGridPositionList()
    {
        List<GridPosition> validGridPositionsList = new List<GridPosition>();
        GridPosition unitGridPosition=unit.GetGridPosition();
        return new List<GridPosition> { unitGridPosition };
    }

    public override int GetActionPointCost()
    {
        return 1;
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        return new EnemyAIAction { gridPosition = gridPosition , actionValue=0};
    }
}
