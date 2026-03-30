using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractAction : BaseAction
{
    private int maxInteractDistance = 1;
    
    private void Update()
    {
        if (!isActive)
        {
            return;
        }

        
    }

    public override string GetActionName()
    {
        return "Interact";
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        return new EnemyAIAction {gridPosition = gridPosition, actionValue=0};
    }

    public override List<GridPosition> GetValidGridPositionList()
    {
        List<GridPosition> validGridPositionsList = new List<GridPosition>();
        GridPosition currentGridPosition = unit.GetGridPosition();
        for (int x = -maxInteractDistance; x <= maxInteractDistance; x++)
        {
            for (int z = -maxInteractDistance; z <= maxInteractDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + currentGridPosition;
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }

                int testDistance = LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, currentGridPosition);
                if (testDistance > maxInteractDistance * GridSystemVisual.instance.GetHEXDISTANCE())
                {
                    continue;
                }

                Interactable interactable = LevelGrid.Instance.GetInteractableAtGridPosition(testGridPosition);
                if (interactable == null)
                {
                    continue;
                }


                validGridPositionsList.Add(testGridPosition);
            }
        }

        return validGridPositionsList;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionCompleted)
    {
        Interactable interactable = LevelGrid.Instance.GetInteractableAtGridPosition(gridPosition);
        
        ActionStart(onActionCompleted);
        interactable.Interact(OnInteractComplete);
    }

    private void OnInteractComplete()
    {
        ActionCompleted();
    }
}
