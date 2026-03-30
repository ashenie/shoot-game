using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridSystemVisual : MonoBehaviour
{
    const int HEX_DISTANCE = 10;
    public static GridSystemVisual instance { get; private set; }


    [Serializable]
    public struct GridVisualTypeMaterial
    {
        public GridVisualType gridVisualType;
        public Material material;
    }
    
    public enum GridVisualType
    {
        White,
        Blue,
        Red,
        Yellow,
        RedSoft
    }

    [SerializeField] private List<GridVisualTypeMaterial> gridVisualTypeMaterialList; 
    [SerializeField] private Transform gridSystemVisualSinglePrefab;
    private GridSystemVisualSingle[,] gridSystemVisualSingleArray;
    private GridSystemVisualSingle lastSelectedGridSystemVisualSingle;
    public void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }
    private void Start()
    {
        gridSystemVisualSingleArray = new GridSystemVisualSingle[
            LevelGrid.Instance.GetWidth(),
            LevelGrid.Instance.GetHeight()];

        for(int x = 0; x < LevelGrid.Instance.GetWidth(); x++)
        {
            for(int z=0;z< LevelGrid.Instance.GetHeight(); z++)
            {
                GridPosition gridPosition = new GridPosition(x,z);
                Transform gridSystemVisualPrefabTransform=GameObject.Instantiate(gridSystemVisualSinglePrefab, LevelGrid.Instance.GetWorldPosition(gridPosition),Quaternion.identity);
                gridSystemVisualSingleArray[x,z]=gridSystemVisualPrefabTransform.GetComponent<GridSystemVisualSingle>();
            }
        }
        ;
        UnitActionSystem.Instance.OnSelectedActionChanged += UnitActionSystem_OnSelectedActionChanged;
        LevelGrid.Instance.OnAnyUnitMovedGridPosition += LevelGrid_OnAnyUnitMovedGridPosition;
        UnitBuildingActionSystem.Instance.OnSelectedUnitBuildingActionChanged += UnitBuildingActionSystem_OnSelectedUnitBuildingActionChanged;
        //初始化
        UpdateUnitGridVisual();

        
    }

    private void UnitBuildingActionSystem_OnSelectedUnitBuildingActionChanged(object sender, EventArgs e)
    {
        UpdateBuildingGridVisual();
    }

    private void Update()
    {
        if (lastSelectedGridSystemVisualSingle != null)
        {
            lastSelectedGridSystemVisualSingle.HideSelected();
        }
        Vector3 mouseWorldPosition = MouseWorld.GetPosition();
        GridPosition gridPosition=LevelGrid.Instance.GetGridPosition(mouseWorldPosition);
        if (LevelGrid.Instance.isValidGridPosition(gridPosition))
        {
            lastSelectedGridSystemVisualSingle = gridSystemVisualSingleArray[gridPosition.x, gridPosition.z];
        }
        if(lastSelectedGridSystemVisualSingle != null)
        {
            lastSelectedGridSystemVisualSingle.ShowSelected();
        }

    }
    private void LevelGrid_OnAnyUnitMovedGridPosition(object sender, System.EventArgs e)
    {
        UpdateUnitGridVisual();
    }

    private void UnitActionSystem_OnSelectedActionChanged(object sender, System.EventArgs e)
    {
        UpdateUnitGridVisual();
    }

    private void UpdateBuildingGridVisual()
    {
        
        UnitBuilding unitBuilding = UnitBuildingActionSystem.Instance.GetSelectedUnitBuilding();
        
        if (unitBuilding == null)
        {
            return;
        }
        HideAllGridPosition();
        BuildingBaseAction selectedUnitBuildingAction = UnitBuildingActionSystem.Instance.GetBuildingBaseAction();
        GridVisualType gridVisualType;
        switch (selectedUnitBuildingAction)
        {
            default:
            case BuildingCreatUnitAction buildingCreatUnitAction:
                gridVisualType = GridVisualType.Blue;
                break;
            case BuildingCreatUnitFAction buildingCreatUnitFAction:
                gridVisualType = GridVisualType.Yellow;
                break;
        }
        
        ShowValidGridPosition(selectedUnitBuildingAction.GetValidGridPositionList(), gridVisualType);
    }

    private void UpdateUnitGridVisual()
    {
        
        Unit selectedUnit = UnitActionSystem.Instance.GetSelectedUnit();
        if (selectedUnit == null)
        {
            return;
        }
        HideAllGridPosition();
        BaseAction selectedUnitAction = UnitActionSystem.Instance.GetBaseAction();
        GridVisualType gridVisualType;
        switch (selectedUnitAction)
        {
            default:
            case MoveAction moveAction:
                gridVisualType = GridVisualType.White;
                break;
            case SpinAction spinAction:
                gridVisualType = GridVisualType.Blue;
                break;
            case ShootAction shootAction:
                gridVisualType = GridVisualType.Red;
                ShowShootGridPositionRange(selectedUnit.GetGridPosition(), shootAction.GetMaxShootDistance(), GridVisualType.RedSoft);
                break;
            case GrenadeAction grenadeAction:
                gridVisualType = GridVisualType.Yellow;
                
                break;
            case SwordAction swordAction:
                gridVisualType = GridVisualType.Red;
                ShowSwordGridPositionRange(selectedUnit.GetGridPosition(), swordAction.GetMaxSwordDistance(), GridVisualType.RedSoft);
                break;
            case InteractAction interactAction:
                gridVisualType = GridVisualType.Blue;
                break;
        }
        ShowValidGridPosition(selectedUnitAction.GetValidGridPositionList(),gridVisualType);
        
    }

    public void HideAllGridPosition()
    {
        for (int x = 0; x < LevelGrid.Instance.GetWidth(); x++)
        {
            for (int z = 0; z < LevelGrid.Instance.GetHeight(); z++)
            {
                gridSystemVisualSingleArray[x, z].Hide();
            }
        }
    }
    
    public void ShowValidGridPosition(List<GridPosition> gridPositionList,GridVisualType gridVisualType)
    {
        
        foreach(GridPosition gridPosition in gridPositionList)
        {
            
            gridSystemVisualSingleArray[gridPosition.x, gridPosition.z].Show(GetGridVisualTypeMaterial(gridVisualType));
        }
    }

    private Material GetGridVisualTypeMaterial(GridVisualType gridVisualType)
    {
        foreach(GridVisualTypeMaterial gridVisualTypeMaterial in gridVisualTypeMaterialList)
        {
            if(gridVisualTypeMaterial.gridVisualType == gridVisualType)
            {
                return gridVisualTypeMaterial.material;
            }
        }
        Debug.LogError("Could not find GridVisualTypeMaterial for GridVisualType" + gridVisualType);
        return null;
    }

    private void ShowShootGridPositionRange(GridPosition gridPosition,int range, GridVisualType gridVisualType)
    {
        List<GridPosition> validGridPositionsList = new List<GridPosition>();

        for (int x = -range; x <= range; x++)
        {
            for(int z=-range; z <= range; z++)
            {
                ;
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + gridPosition;
                int testDistance = LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, gridPosition);
                if (testDistance > range*HEX_DISTANCE)//10表示六边形中心距离
                {
                    continue;
                }
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }
                validGridPositionsList.Add(testGridPosition);

            }
        }
        ShowValidGridPosition(validGridPositionsList, gridVisualType);
    }

    private void ShowSwordGridPositionRange(GridPosition gridPosition, int range, GridVisualType gridVisualType)
    {
        List<GridPosition> validGridPositionsList = new List<GridPosition>();

        for (int x = -range; x <= range; x++)
        {
            for (int z = -range; z <= range; z++)
            {
                
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = offsetGridPosition + gridPosition;
                int testDistance = LevelGrid.Instance.GetDistanceBetweenGridPosition(testGridPosition, gridPosition);
                if (testDistance > range * HEX_DISTANCE)//10表示六边形中心距离
                {
                    continue;
                }
                if (!LevelGrid.Instance.isValidGridPosition(testGridPosition))
                {
                    continue;
                }
                validGridPositionsList.Add(testGridPosition);

            }
        }
        ShowValidGridPosition(validGridPositionsList, gridVisualType);
    }

    public int GetHEXDISTANCE()
    {
        return HEX_DISTANCE;
    }
    
}
