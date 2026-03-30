using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveAction : BaseAction
{
    // Start is called before the first frame update
    private List<Vector3> targetPositionList;
    private float moveSpeed;
    private int currentPositionIndex;
    
    
    

    public event EventHandler OnStartMoving;
    public event EventHandler OnStopMoving;

    

    private void Update()
    {
        if (!isActive)
        {
            return;
        }
        float stoppingDistance = 0.1f;
        Vector3 targetPosition = targetPositionList[currentPositionIndex];
        Vector3 moveDirection = (targetPosition - transform.position).normalized;
        float rotateSpeed = 20f;
        transform.forward = Vector3.Lerp(transform.forward, moveDirection, rotateSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, targetPosition) > stoppingDistance)
        {
            WarOfFogManager.Instance.HideFog(unit, unit.GetGridPosition());
            WarOfFogManager.Instance.ShowFog(unit, LevelGrid.Instance.GetGridPosition(targetPosition));
            moveSpeed = 4f;
            transform.position += moveSpeed * moveDirection * Time.deltaTime;
            
        }
        else
        {
            currentPositionIndex++;
            if (currentPositionIndex>=targetPositionList.Count)
            {
                OnStopMoving?.Invoke(this, EventArgs.Empty);
                ActionCompleted();
            }
            
        }
        
    }

    public override void TakeAction(GridPosition targetPosition, Action onActionCompleted)
    {
        List<GridPosition> gridPositionList = Pathfinding.Instance.FindPath(unit.GetGridPosition(), targetPosition, out int pathLength);
        currentPositionIndex = 0;
        targetPositionList = new List<Vector3>{};
        foreach(GridPosition gridPosition in gridPositionList)
        {
            targetPositionList.Add(LevelGrid.Instance.GetWorldPosition(gridPosition));
        }

        OnStartMoving?.Invoke(this, EventArgs.Empty);
        ActionStart(onActionCompleted);
    }
    


    public override List<GridPosition> GetValidGridPositionList()
    {
        List<GridPosition > validGridPositionsList = new List<GridPosition>();
        GridPosition currentGridPosition=unit.GetGridPosition();
        int moveDistance=unit.GetCurrentMoveDistance();
        for(int x=-moveDistance; x <= moveDistance; x++)
        {
            for(int z = -moveDistance; z <= moveDistance; z++)
            {
                GridPosition offsetGridPosition=new GridPosition(x,z);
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
                if (!Pathfinding.Instance.IsWalkableGridPosition(testGridPosition))
                {
                    continue;
                }
                if (!Pathfinding.Instance.HasPath(currentGridPosition, testGridPosition))
                {
                    continue;
                }
                int pathfindingDistanceMultipler = 10;
                if(Pathfinding.Instance.GetPathLength(currentGridPosition, testGridPosition) > moveDistance * pathfindingDistanceMultipler)//40
                {
                    continue;
                }
                validGridPositionsList.Add(testGridPosition);
            }
        }

        return validGridPositionsList;
    }

    public override string GetActionName()
    {
        return "Move";
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        int targetCountAtGridPosition=unit.GetAction<ShootAction>().GetTargetCountAtPosition(gridPosition);
        return new EnemyAIAction { gridPosition = gridPosition, actionValue = 10*targetCountAtGridPosition };
    }

    


}
