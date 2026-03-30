using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGrid : MonoBehaviour
{
    [SerializeField] private Transform GridDebugObjectPrefab;
    private GridSystemHex<GridObject> gridSystem;
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float cellSize;
    public static LevelGrid Instance { get; private set; }

    public event EventHandler OnAnyUnitMovedGridPosition;

    private void Awake()
    {
        Instance = this;
        gridSystem = new GridSystemHex<GridObject>(width,height,cellSize,(GridSystemHex<GridObject> g,GridPosition gridPosition)=>new GridObject(g,gridPosition));
        //gridSystem.createDebugObject(GridDebugObjectPrefab);
    }

    private void Start()
    {
        Pathfinding.Instance.SetUp(width, height, cellSize);
        WarOfFogManager.Instance.SetUp(width, height, cellSize);
    }

    public void AddUnitAtGridPosition(Unit unit, GridPosition gridPosition)
    {
        GridObject gridObject=gridSystem.GetGridObject(gridPosition);
        gridObject.AddUnit(unit);
    }

    public void AddBuildingAtGridPosition(UnitBuilding unitBuilding, GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.SetUnitBuilding(unitBuilding);
    }

    public List<Unit> GetUnitListAtGridPosition(GridPosition gridPosition) 
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.GetUnitList();
    }

    public void RemoveUnitAtGridPosition(GridPosition gridPosition,Unit unit)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.RemoveUnit(unit);
    }
    public GridPosition GetGridPosition(Vector3 WorldPosition)=>gridSystem.GetGridPosition(WorldPosition);
    

    public Vector3 GetWorldPosition(GridPosition gridPosition)=>gridSystem.GetWorldPosition(gridPosition);

    public void MoveUnitToGridPosition(GridPosition gridPosition,GridPosition newGridPosition,Unit unit)
    {
        RemoveUnitAtGridPosition(gridPosition,unit);
        AddUnitAtGridPosition(unit,newGridPosition);
        OnAnyUnitMovedGridPosition?.Invoke(this,EventArgs.Empty);
    }

    public bool isValidGridPosition(GridPosition gridPosition)=>gridSystem.isValidGridPosition(gridPosition);

    public bool HasAnyUnitObjectOnGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.HasAnyUnit();
    }

    public Unit GetUnitAtGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.GetUnit();
    }

    public Interactable GetInteractableAtGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        return gridObject.GetInteractable();
    }

    public void SetInteractableAtGridPosition(GridPosition gridPosition,Interactable interactable)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.SetInteractable(interactable);
    }

    public void RemoveInteractableAtGridPosition(GridPosition gridPosition)
    {
        GridObject gridObject = gridSystem.GetGridObject(gridPosition);
        gridObject.RemoveInteractable();
    }

    public int GetWidth()=>gridSystem.GetWidth();
    public int GetHeight()=>gridSystem.GetHeight();

    public float GetCellSize() => gridSystem.GetCellSize();

    public int GetDistanceBetweenGridPosition(GridPosition gridPositionA,GridPosition gridPositionB)
    {
        int testDistance = Mathf.RoundToInt(Vector3.Distance(gridSystem.GetWorldPosition(gridPositionA), gridSystem.GetWorldPosition(gridPositionB)) *5);
        return  testDistance;
    }


}
