using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarOfFog
{
    
    private bool isObstract;
    private GridPosition gridPosition;
    private List<Unit> unitList;
    private List<Unit> enemyUnitList;
    private List<UnitBuilding> unitBuildingList;
    private List<UnitBuilding> enemyUnitBuildingList;

    public WarOfFog(GridPosition gridPosition)
    {
        this.gridPosition = gridPosition;
        unitList= new List<Unit>();
        enemyUnitList= new List<Unit>();
        unitBuildingList=new List<UnitBuilding>();
        enemyUnitBuildingList= new List<UnitBuilding>();
        isObstract = false;
    }

    public GridPosition GetGridPosition()
    {
        return gridPosition;
    }


    public bool GetIsObstract()
    {
        return isObstract;
    }

    public void SetIsObstract(bool isObstract)
    {
        this.isObstract = isObstract;
    }

    public void AddUnit(Unit unit)
    {
        if (unit.IsEnemy())
        {
            enemyUnitList.Add(unit);
        }
        else
        {
            unitList.Add(unit);
        }
        
    }

    public void RemoveUnit(Unit unit)
    {
        if(unit.IsEnemy())
        {
            enemyUnitList.Remove(unit);
        }
        else
        {
            unitList.Remove(unit);
        }
    }

    public bool IsUnitListEmpty()
    {
        return unitList.Count == 0;
        //if (unit.IsEnemy())
        //{
        //    return enemyUnitList.Count == 0;
        //}
        //else
        //{
        //    return unitList.Count == 0;
        //}

    }

    public bool HasUnit(Unit unit)
    {
        if (unit.IsEnemy())
        {
            return enemyUnitList.Contains(unit);
        }
        else
        {
            return unitList.Contains(unit);
        }
    }

    public void AddUnitBuilding(UnitBuilding unitBuilding)
    {
        if (unitBuilding.GetIsEnemy())
        {
            enemyUnitBuildingList.Add(unitBuilding);
        }
        else
        {
            unitBuildingList.Add(unitBuilding);
        }

    }

    public void RemoveUnitBuilding(UnitBuilding unitBuilding)
    {
        if (unitBuilding.GetIsEnemy())
        {
            enemyUnitBuildingList.Remove(unitBuilding);
        }
        else
        {
            unitBuildingList.Remove(unitBuilding);
        }
    }

    public bool IsUnitBuildingListEmpty()
    {
        return unitBuildingList.Count == 0;
        //if (unitBuilding.GetIsEnemy())
        //{
        //    return enemyUnitBuildingList.Count == 0;
        //}
        //else
        //{
        //    return unitBuildingList.Count == 0;
        //}

    }

    public bool HasUnitBuilding(UnitBuilding unitBuilding)
    {
        if (unitBuilding.GetIsEnemy())
        {
            return enemyUnitBuildingList.Contains(unitBuilding);
        }
        else
        {
            return unitBuildingList.Contains(unitBuilding);
        }
        
    }



    public override string ToString()
    {
        string unitString = "";
        foreach (Unit unit in unitList)
        {
            unitString += unit + "\n";
        }
        if(unitList.Count > 0)
        {
            return gridPosition.ToString() + "\n" + unitString + "\n" + unitList[0].GetAdditionalDamage();
        }
        if(enemyUnitList.Count > 0)
        {
            return gridPosition.ToString() + "\n" + unitString + "\n" + enemyUnitList[0].GetAdditionalDamage();
        }
        return gridPosition.ToString() + "\n" + unitString+"\n";
    }
}
