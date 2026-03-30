using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class WarOfFogManager : MonoBehaviour
{
    public static WarOfFogManager Instance { get; private set; }

    public event EventHandler<OnUnitFogMovingArgs> OnUnitFogShowing;
    public event EventHandler<OnUnitFogMovingArgs> OnUnitFogLeaving;  
    public class OnUnitFogMovingArgs : EventArgs
    {
        public Unit unitMoving;
    }

    public event EventHandler<OnUnitBuildingFogArgs> OnUnitBuildingFogBuilded;
    public event EventHandler<OnUnitBuildingFogArgs> OnUnitBuildingFogDestroyed;
    public class OnUnitBuildingFogArgs : EventArgs
    {
        public UnitBuilding unitBuildingBuilded;
    }

    [SerializeField] private Transform warOfFogDebugPrefab;
    [SerializeField] private LayerMask obstractLayerMask;

    private int width;
    private int height;
    private float cellSize;
    private GridSystemHex<WarOfFog> gridSystem;
    private int maxVisualDistance = 5;

    

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        
    }

    public void SetUp(int width, int height, float cellSize)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        gridSystem = new GridSystemHex<WarOfFog>(width, height, cellSize, (GridSystemHex<WarOfFog> g, GridPosition gridPosition) => new WarOfFog(gridPosition));
        gridSystem.createDebugObject(warOfFogDebugPrefab);

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                GridPosition gridPosition = new GridPosition(x, z);
                Vector3 worldPosition = LevelGrid.Instance.GetWorldPosition(gridPosition);
                float raycastOffsetDistance = 5f;
                if (Physics.Raycast(worldPosition + Vector3.down * raycastOffsetDistance, Vector3.up, raycastOffsetDistance * 2, obstractLayerMask))
                {
                    GetNode(new GridPosition(x,z)).SetIsObstract(true);
                }
            }
        }

    }

    public void ShowFog(Unit unit,GridPosition currentGridPosition)
    {
        for (int x = -maxVisualDistance; x <= maxVisualDistance; x++)
        {
            for (int z = -maxVisualDistance; z <= maxVisualDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + currentGridPosition;
                //有效
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }
                //变换成为六边形
                int testDistance = LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, currentGridPosition);
                if (testDistance > maxVisualDistance * GridSystemVisual.instance.GetHEXDISTANCE())
                {
                    continue;
                }
                //还要考虑障碍
                //

                List<WarOfFog> list = GetRayFogList(currentGridPosition,testGridPosition);
                if(IsHasObstractOnRayo(list))
                {
                    continue;
                }



                if (!GetNode(testGridPosition).HasUnit(unit))
                {
                    GetNode(testGridPosition).AddUnit(unit);
                }

                
                OnUnitFogShowing?.Invoke(this, new OnUnitFogMovingArgs { unitMoving = unit });
                
            }
        }
    }

    public void UnitBuildingShowFog(UnitBuilding unitBuilding, GridPosition currentGridPosition)
    {
        for (int x = -maxVisualDistance; x <= maxVisualDistance; x++)
        {
            for (int z = -maxVisualDistance; z <= maxVisualDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + currentGridPosition;
                //有效
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }
                //变换成为六边形
                int testDistance = LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, currentGridPosition);
                if (testDistance > maxVisualDistance * GridSystemVisual.instance.GetHEXDISTANCE())
                {
                    continue;
                }
                //还要考虑障碍
                //

                List<WarOfFog> list = GetRayFogList(currentGridPosition, testGridPosition);
                if (IsHasObstractOnRayo(list))
                {
                    continue;
                }



                if (!GetNode(testGridPosition).HasUnitBuilding(unitBuilding))
                {
                    GetNode(testGridPosition).AddUnitBuilding(unitBuilding);
                }


                OnUnitBuildingFogBuilded?.Invoke(this, new OnUnitBuildingFogArgs { unitBuildingBuilded = unitBuilding });

            }
        }
    }

    public void HideFog(Unit unit, GridPosition currentGridPosition)
    {
        for (int x = -maxVisualDistance; x <= maxVisualDistance; x++)
        {
            for (int z = -maxVisualDistance; z <= maxVisualDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + currentGridPosition;
                //有效
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }
                //变换成为六边形
                int testDistance = LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, currentGridPosition);
                if (testDistance > maxVisualDistance * GridSystemVisual.instance.GetHEXDISTANCE())
                {
                    continue;
                }

                GetNode(testGridPosition).RemoveUnit(unit);
                OnUnitFogLeaving?.Invoke(this, new OnUnitFogMovingArgs { unitMoving = unit });
            }
        }
    }

    public void UnitBuildingHideFog(UnitBuilding unitBuilding, GridPosition currentGridPosition)
    {
        for (int x = -maxVisualDistance; x <= maxVisualDistance; x++)
        {
            for (int z = -maxVisualDistance; z <= maxVisualDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + currentGridPosition;
                //有效
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }
                //变换成为六边形
                int testDistance = LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, currentGridPosition);
                if (testDistance > maxVisualDistance * GridSystemVisual.instance.GetHEXDISTANCE())
                {
                    continue;
                }

                GetNode(testGridPosition).RemoveUnitBuilding(unitBuilding);
                OnUnitBuildingFogDestroyed?.Invoke(this, new OnUnitBuildingFogArgs { unitBuildingBuilded = unitBuilding });
            }
        }
    }

    private WarOfFog GetNode(GridPosition gridPosition)
    {
        return gridSystem.GetGridObject(gridPosition);
    }
    private WarOfFog GetNode(int x,int z)
    {
        return gridSystem.GetGridObject(new GridPosition(x,z));
    }


    private List<WarOfFog> GetRayFogList(GridPosition currentGridPosition,GridPosition observerGridPosition)
    {
        List<WarOfFog> observeWarOfFogList= new List<WarOfFog>();

        Vector3 currentWorldPosition=LevelGrid.Instance.GetWorldPosition(currentGridPosition)+ new Vector3(0, 0, 0.1f);
        Vector3 observerWorldPosition = LevelGrid.Instance.GetWorldPosition(observerGridPosition)+new Vector3(0,0,0.1f);
        Vector3 observeDir=(currentWorldPosition - observerWorldPosition).normalized;
        

        while (true)
        {
            if(LevelGrid.Instance.GetGridPosition(observerWorldPosition)== currentGridPosition)
            {
                break;
            }
            observerWorldPosition += observeDir;
            if (LevelGrid.Instance.GetGridPosition(observerWorldPosition) == observerGridPosition)
            {
                continue;
            }
            
            WarOfFog obRay = GetNode(LevelGrid.Instance.GetGridPosition(observerWorldPosition));
            observeWarOfFogList.Add(obRay);
        }
        

        return observeWarOfFogList;
    }

    private bool IsHasObstractOnRayo(List<WarOfFog> warOfFogList)
    {
        if(warOfFogList.Count == 0)
            return false;
        foreach(WarOfFog warOfFog in warOfFogList)
        {
            if (warOfFog.GetIsObstract())
            {
                return true;
            }
        }
        return false;
    }

    private List<WarOfFog> GetNeighbourList(WarOfFog currentNode)
    {
        List<WarOfFog> neighbourList = new List<WarOfFog>();
        GridPosition gridPosition = currentNode.GetGridPosition();

        if (gridPosition.x - 1 >= 0)
        {
            neighbourList.Add(GetNode(gridPosition.x - 1, gridPosition.z));

        }
        if (gridPosition.x + 1 < gridSystem.GetWidth())
        {
            neighbourList.Add(GetNode(gridPosition.x + 1, gridPosition.z));

        }
        if (gridPosition.z - 1 >= 0)
        {
            neighbourList.Add(GetNode(gridPosition.x, gridPosition.z - 1));
        }
        if (gridPosition.z + 1 < gridSystem.GetHeight())
        {
            neighbourList.Add(GetNode(gridPosition.x, gridPosition.z + 1));
        }

        bool oddRow = gridPosition.z % 2 == 1;
        if (oddRow)
        {
            if (gridPosition.x + 1 < gridSystem.GetWidth())
            {
                if (gridPosition.z - 1 >= 0)
                {
                    neighbourList.Add(GetNode(gridPosition.x + 1, gridPosition.z - 1));
                }
                if (gridPosition.z + 1 < gridSystem.GetHeight())
                {
                    neighbourList.Add(GetNode(gridPosition.x + 1, gridPosition.z + 1));
                }

            }
        }
        else
        {
            if (gridPosition.x - 1 >= 0)
            {

                if (gridPosition.z - 1 >= 0)
                {
                    neighbourList.Add(GetNode(gridPosition.x - 1, gridPosition.z - 1));
                }
                if (gridPosition.z + 1 < gridSystem.GetHeight())
                {
                    neighbourList.Add(GetNode(gridPosition.x - 1, gridPosition.z + 1));
                }
            }
        }
        return neighbourList;

    }

    public void SetIsObstractGridPosition(GridPosition gridPosition, bool isObstract)
    {
        gridSystem.GetGridObject(gridPosition).SetIsObstract(isObstract);
    }
}
