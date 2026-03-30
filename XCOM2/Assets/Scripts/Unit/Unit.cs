using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Unit : MonoBehaviour
{
    private const int ACTION_POINTS_MAX = 5;
    private const int MAX_MOVE_DISTANCE = 6;
    private const int MAX_ARMOR = 100;

    private HealthSystem healthSystem;
    private GridPosition gridPosition;
    private BaseAction[] baseActionArray;
    private int actionPoints;

    public static event EventHandler OnAnyActionPointsChanged;
    public static event EventHandler OnAnyUnitSpawned;
    public static event EventHandler OnAnyUnitDead;

    
    [SerializeField] private int currentMoveDistance = 3;
    [SerializeField] private int unitActionPoint = 3;
    [SerializeField] private int additionalDamage = 0;
    [SerializeField] private int armor = 0;
    

    [SerializeField] private bool isEnemy;
    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        baseActionArray=GetComponentsInChildren<BaseAction>();
        actionPoints = unitActionPoint;
    }

    private void Start()
    {
        gridPosition=LevelGrid.Instance.GetGridPosition(transform.position);
        LevelGrid.Instance.AddUnitAtGridPosition(this, gridPosition);
        //迷雾初始化
        

        TurnSystem.instance.OnTurnChanged += TurnSystem_OnTurnChanged;
        healthSystem.OnDie += HealthSystem_OnDie;
        OnAnyUnitSpawned?.Invoke(this,EventArgs.Empty);
        
        WarOfFogManager.Instance.ShowFog(this, gridPosition);
    }

    // Update is called once per frame
    private void Update()
    {
        //不用使用直数
        

        GridPosition newGridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        if (newGridPosition != gridPosition)
        {
            GridPosition oldGridPosition = gridPosition;
            gridPosition = newGridPosition;

            LevelGrid.Instance.MoveUnitToGridPosition(oldGridPosition, newGridPosition,this);
            
        }
        
    }
    
    public T GetAction<T>() where T : BaseAction
    {
        foreach(BaseAction action in baseActionArray)
        {
            if(action is T)
            {
                return (T)action;
            }
        }
        return null;
    }


    public GridPosition GetGridPosition()
    {
        return gridPosition;
    }
    public Vector3 GetWorldPosition()
    {
        return transform.position;
    }

    public BaseAction[] GetBaseActionArray()
    {
        return baseActionArray;
    }

    public bool CanSpendActionPoint(BaseAction baseAction)
    {

        return actionPoints >= baseAction.GetActionPointCost(); 
    }

    private void SpendActionPoint(int amount)
    {
        actionPoints -= amount;
        OnAnyActionPointsChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool TrySpendActionPointToTakeAction(BaseAction baseAction)
    {
        if (CanSpendActionPoint((BaseAction)baseAction))
        {
            SpendActionPoint(baseAction.GetActionPointCost());
            return true;
        }
        else
        {
            return false;
        }
    }

    public int GetUnitActionPoints()
    {
        return actionPoints;
    }

    private void TurnSystem_OnTurnChanged(object sender, EventArgs e)
    {
        if ((IsEnemy()&&!TurnSystem.instance.IsPlayerTurn())||(!IsEnemy()&&TurnSystem.instance.IsPlayerTurn()))
        {
            actionPoints = unitActionPoint;
            OnAnyActionPointsChanged?.Invoke(this, EventArgs.Empty);
        }
        
    }

    public void Damage(int damageAmount)
    {
        healthSystem.Damage(damageAmount*MAX_ARMOR/(MAX_ARMOR+armor));
        
    }
    public bool IsEnemy()
    {
        return isEnemy;
    }

    private void HealthSystem_OnDie(object sender, EventArgs e)
    {
        LevelGrid.Instance.RemoveUnitAtGridPosition(gridPosition,this);
        WarOfFogManager.Instance.HideFog(this, gridPosition);
        Destroy(gameObject);
        OnAnyUnitDead?.Invoke(this, EventArgs.Empty);
    }

    public int GetHealth()
    {
        return healthSystem.GetHealth();
    }

    public void CureHealth(int cureHealth)
    {
        healthSystem.CureHealth(cureHealth);
    }

    public int GetAdditionalDamage()
    {
        return additionalDamage;
    }

    public void SetAdditionalDamage(int additionalDamage)
    {
        this.additionalDamage = additionalDamage;
        
    }

    public int GetArmor()
    {
        return armor;
    }

    public void AddArmor(int armor)
    {
        this.armor += armor;
        if (armor >= MAX_ARMOR)
        {
            armor = MAX_ARMOR;
        }
    }

    public int GetUnitActionPoint()
    {
        return unitActionPoint;
    }

    public void AddUnitActionPoint(int actionPoint)
    {
        unitActionPoint += actionPoint;
        if (unitActionPoint >= ACTION_POINTS_MAX)
        {
            unitActionPoint = ACTION_POINTS_MAX;
        }
    }

    public int GetCurrentMoveDistance()
    {
        return currentMoveDistance;
    }

    public void AddCurrentMoveDistance(int additionalMoveDistance)
    {
        currentMoveDistance += additionalMoveDistance;
        if (currentMoveDistance >= MAX_MOVE_DISTANCE)
        {
            currentMoveDistance = MAX_MOVE_DISTANCE;
        }
    }

}
