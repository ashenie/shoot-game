using System.Collections.Generic;

public class GridObject
{
    private GridSystemHex<GridObject> gridSystem;
    private GridPosition gridPosition;
    private List<Unit> unitList;
    private Interactable interactable;
    private UnitBuilding unitBuilding;
    public GridObject(GridSystemHex<GridObject> gridSystem, GridPosition gridPosition)
    {
        this.gridSystem = gridSystem;
        this.gridPosition = gridPosition;
        unitList = new List<Unit>();
    }

    public override string ToString()
    {
        string unitString="";
        foreach (Unit unit in unitList)
        {
            unitString += unit + "\n";
        }
        return gridPosition.ToString()+"\n"+unitString;
    }

    public void AddUnit(Unit unit)
    {
        unitList.Add(unit);
    }
    public void RemoveUnit(Unit unit)
    {
        unitList.Remove(unit);
    }

    public List<Unit> GetUnitList()
    {
        return this.unitList;
    }

    public bool HasAnyUnit()
    {
        return unitList.Count > 0;
    }

    public Unit GetUnit()
    {
        if (HasAnyUnit())
        {
            return unitList[0];
        }
        else
        {
            return null;
        }
    }

    public Interactable GetInteractable()
    {
        return interactable;
    }
    public void SetInteractable(Interactable interactable)
    {
        this.interactable = interactable;
    }

    public void RemoveInteractable()
    {
        this.interactable = null;
    }

    public void SetUnitBuilding(UnitBuilding unitBuilding)
    {
        this.unitBuilding = unitBuilding;
    }

    public UnitBuilding GetUnitBuilding()
    {
        return this.unitBuilding;
    }
}
