using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnitBuildingActionSystem : MonoBehaviour
{
    public static UnitBuildingActionSystem Instance { get; private set; }
    public event EventHandler OnSelectedUnitBuildingChanged;
    public event EventHandler OnSelectedUnitBuildingActionChanged;

    public event EventHandler OnBuildingActionStart;

    [SerializeField] private UnitBuilding selectionUnitBuilding;
    [SerializeField] private LayerMask unitBuildingLayerMask;

    private bool isBusy;
    private BuildingBaseAction selectedBuildingBaseAction;

    private void Awake()
    {
        Instance = this;
        isBusy = false;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        if (isBusy)
        {
            return;
        }
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        if (!TurnSystem.instance.IsPlayerTurn())
        {
            return;
        }

        if (TryHandleUnitBuildingSelection())
        {
            return;
        }

        HandleSelectedBuildingAction();
    }

    private void HandleSelectedBuildingAction()
    {
        if (selectedBuildingBaseAction == null)
        {
            return;
        }
        if (InputManager.Instance.IsMouseLeftButtonDown())
        {
            GridPosition mouseGridPosition = LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition());
            if (!selectedBuildingBaseAction.isValidGridPosition(mouseGridPosition))
            {
                return;
            }
            if (!selectionUnitBuilding.TrySpendBuildingPointToTakeBuildingAction(selectedBuildingBaseAction))
            {
                return;
            }
            SetBusy();
            selectedBuildingBaseAction.TakeBuildingAction(mouseGridPosition, ClearBusy);
            OnBuildingActionStart?.Invoke(this, EventArgs.Empty);
        }
    }

    private void SetBusy()
    {
        isBusy = true;
        
    }

    private void ClearBusy()
    {
        isBusy = false;
        
    }

    private bool TryHandleUnitBuildingSelection()
    {
        if (InputManager.Instance.IsMouseLeftButtonDown())
        {
            
            Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.GetMouseScreenPosition());
            if (Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, unitBuildingLayerMask))
            {
                if (raycastHit.transform.TryGetComponent<UnitBuilding>(out UnitBuilding unitBuilding))
                {
                    
                    if (unitBuilding == selectionUnitBuilding)
                    {
                        return false;
                    }
                    
                    if (unitBuilding.GetIsEnemy())
                    {
                        return false;
                    }
                    
                    SetSelectedUnitBuilding(unitBuilding);
                    UnitActionSystem.Instance.SetSelectedUnit(null);
                    return true;
                }
            }
        }

        return false;
    }

    public void SetSelectedUnitBuilding(UnitBuilding unitBuilding)
    {
        selectionUnitBuilding = unitBuilding;
        if (selectionUnitBuilding == null)
        {
            SetBuildingBaseAction(null);
        }
        else
        {
            
            SetBuildingBaseAction(selectionUnitBuilding.GetBuildingAction<BuildingCreatUnitAction>());
        }
        OnSelectedUnitBuildingChanged?.Invoke(this, new EventArgs());
    }

    public UnitBuilding GetSelectedUnitBuilding()
    {

        return selectionUnitBuilding;
    }

    public void SetBuildingBaseAction(BuildingBaseAction buildingBaseAction)
    {
        selectedBuildingBaseAction = buildingBaseAction;
        OnSelectedUnitBuildingActionChanged?.Invoke(this, new EventArgs());
    }

    public BuildingBaseAction GetBuildingBaseAction()
    {
        return selectedBuildingBaseAction;
    }

}
