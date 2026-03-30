using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class SwordAction : BaseAction
{
    public event EventHandler onSwordActionStarted;
    public event EventHandler onSwordActionCompleted;

    private enum State
    {
        SwingSwordBeforeHit,
        SwingSwordAfterHit,
    }
    private State state;
    private float stateTimer;
    private int maxSwordDistance=1;
    private Unit targetUnit;
    private int swordDamage = 100;

    private void Update()
    {
        if (!isActive)
        {
            return;
        }

        stateTimer -= Time.deltaTime;

        switch (state)
        {
            case State.SwingSwordBeforeHit:
                float rotateSpeed = 20f;
                Vector3 amingDirection = (targetUnit.GetWorldPosition() - unit.GetWorldPosition()).normalized;
                transform.forward = Vector3.Lerp(transform.forward, amingDirection, rotateSpeed * Time.deltaTime);
                break;
            case State.SwingSwordAfterHit:
                
                break;
            

        }
        if (stateTimer <= 0f)
        {
            NextState();
        }
    }
    private void NextState()
    {
        switch (state)
        {
            case State.SwingSwordBeforeHit:
                state = State.SwingSwordAfterHit;
                float afterHitStateTime = 0.5f;
                stateTimer = afterHitStateTime;
                targetUnit.Damage(swordDamage);
                break;
            
            case State.SwingSwordAfterHit:
                onSwordActionCompleted?.Invoke(this, EventArgs.Empty);
                ActionCompleted();
                break;
        }

    }

    public override string GetActionName()
    {
        return "Sword";
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        return new EnemyAIAction { gridPosition = gridPosition, actionValue = 200 };
    }

    public override List<GridPosition> GetValidGridPositionList()
    {
        List<GridPosition> validGridPositionsList = new List<GridPosition>();
        GridPosition currentGridPosition = unit.GetGridPosition();
        for (int x = -maxSwordDistance; x <= maxSwordDistance; x++)
        {
            for (int z = -maxSwordDistance; z <= maxSwordDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + currentGridPosition;
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }

                if (!LevelGrid.Instance.HasAnyUnitObjectOnGridPosition(testGridPosition))
                {
                    continue;
                }
                int testDistance = LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, currentGridPosition);
                if (testDistance > maxSwordDistance * GridSystemVisual.instance.GetHEXDISTANCE())//10表示六边形中心距离
                {
                    continue;
                }

                Unit targetUnit = LevelGrid.Instance.GetUnitAtGridPosition(testGridPosition);
                if (targetUnit.IsEnemy() == unit.IsEnemy())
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
        targetUnit=LevelGrid.Instance.GetUnitAtGridPosition(gridPosition);
        state = State.SwingSwordBeforeHit;
        float beforeHitStateTime = 0.7f;
        stateTimer = beforeHitStateTime;
        onSwordActionStarted?.Invoke(this, EventArgs.Empty);
        ActionStart(onActionCompleted);
    }

    public int GetMaxSwordDistance()
    {
        return maxSwordDistance;
    }
}
