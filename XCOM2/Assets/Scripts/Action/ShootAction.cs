using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShootAction : BaseAction
{
    
    [SerializeField] private LayerMask obstaclesLayerMask;
    [SerializeField] private int maxShootDistance = 4;
    private enum State { Aiming, Shooting, Cooloff};

    private State state;
    private float stateTimer;
    private Unit targetUnit;
    private bool canShootBullet;

    private int shootDamageAmount = 40;

    public class OnShootEventArgs : EventArgs
    {
        public Unit targetUnit;
        public Unit shootingUnit;
    }

    public event EventHandler<OnShootEventArgs> OnStartShooting;
    public static event EventHandler<OnShootEventArgs> OnAnyStartShooting;

    private void Update()
    {
        if (!isActive)
        {
            return;
        }

        stateTimer-=Time.deltaTime;

        switch (state)
        {
            case State.Aiming:
                float rotateSpeed = 20f;
                Vector3 amingDirection=(targetUnit.GetWorldPosition()-unit.GetWorldPosition()).normalized;
                transform.forward = Vector3.Lerp(transform.forward, amingDirection, rotateSpeed * Time.deltaTime);
                break;
            case State.Shooting:
                if (canShootBullet)
                {
                    canShootBullet = false;
                    Shoot();
                }
                break;
            case State.Cooloff:
                break;

        }
        if (stateTimer <= 0f)
        {
            NextState();
        }
        
    }

    private void Shoot()
    {
        OnAnyStartShooting?.Invoke(this, new OnShootEventArgs { targetUnit = this.targetUnit, shootingUnit = this.unit });
        OnStartShooting?.Invoke(this,new OnShootEventArgs {targetUnit=this.targetUnit,shootingUnit=this.unit });
        targetUnit.Damage(shootDamageAmount+unit.GetAdditionalDamage());
        
    }

    

    private void NextState()
    {
        switch (state)
        {
            case State.Aiming:
                state = State.Shooting;
                float shootingStateTime = 0.1f;
                stateTimer = shootingStateTime;
                break;
            case State.Shooting:
                state = State.Cooloff;
                float cooloffStateTime = 0.5f;
                stateTimer = cooloffStateTime;
                break;
            case State.Cooloff:
                ActionCompleted();
                break;
        }
        
    }


    public override string GetActionName()
    {
        return "Shoot";
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionCompleted)
    {
        

        state= State.Aiming;
        float aimingStateTime = 1.0f;
        stateTimer= aimingStateTime;
        targetUnit=LevelGrid.Instance.GetUnitAtGridPosition(gridPosition);
        canShootBullet = true;
        ActionStart(onActionCompleted);
    }

    public override List<GridPosition> GetValidGridPositionList()
    {
        GridPosition currentGridPosition = unit.GetGridPosition();
        return GetValidActionGridPositionList(currentGridPosition);
    }

    public List<GridPosition> GetValidActionGridPositionList(GridPosition currentGridPosition)
    {
        List<GridPosition> validGridPositionsList = new List<GridPosition>();
        
        for (int x = -maxShootDistance; x <= maxShootDistance; x++)
        {
            for (int z = -maxShootDistance; z <= maxShootDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + currentGridPosition;
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }
                //变换成为六边形
                int testDistance=LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, currentGridPosition);
                if (testDistance > maxShootDistance* GridSystemVisual.instance.GetHEXDISTANCE())
                {
                    continue;
                }

                if (!LevelGrid.Instance.HasAnyUnitObjectOnGridPosition(testGridPosition))
                {
                    continue;
                }
                Unit targetUnit=LevelGrid.Instance.GetUnitAtGridPosition(testGridPosition);
                if (targetUnit.IsEnemy()==unit.IsEnemy())
                {
                    continue;
                }

                Vector3 unitWorldPosition = LevelGrid.Instance.GetWorldPosition(currentGridPosition);
                Vector3 shootDir=(targetUnit.GetWorldPosition()-unitWorldPosition).normalized;
                float unitShoulderHeight = 1.7f;
                if (Physics.Raycast(unitWorldPosition + Vector3.up * unitShoulderHeight, shootDir, Vector3.Distance(unitWorldPosition, targetUnit.GetWorldPosition()), obstaclesLayerMask))
                {
                    continue;
                }

                validGridPositionsList.Add(testGridPosition);
            }
        }

        return validGridPositionsList;
    }

    public Unit GetTargetUnit()
    {
        return targetUnit;
    }

    public int GetMaxShootDistance()
    {
        return maxShootDistance;
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        Unit targetUnit = LevelGrid.Instance.GetUnitAtGridPosition(gridPosition);
        return new EnemyAIAction { gridPosition = gridPosition, actionValue = 100 + 100 - targetUnit.GetHealth() };
    }

    public int GetTargetCountAtPosition(GridPosition gridPosition)
    {
        return GetValidActionGridPositionList(gridPosition).Count;
    }
    
}
