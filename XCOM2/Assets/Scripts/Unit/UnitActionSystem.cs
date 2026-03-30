using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class UnitActionSystem : MonoBehaviour
{
    public static UnitActionSystem Instance { get; private set; }
    public event EventHandler OnSelectedUnitChanged;
    public event EventHandler OnSelectedActionChanged;
    public event EventHandler<bool> OnBusyChanged;
    public event EventHandler OnActionStart;

    [SerializeField] private Unit selectionUnit;
    [SerializeField] private LayerMask unitLayerMask;

    private bool isBusy;
    private BaseAction selectedAction;
    private void Awake()
    {
        Instance = this;
        isBusy = false;
        
    }

    private void Start()
    {
        SetSelectedUnit(selectionUnit);
        
    }

    // Update is called once per frame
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

        if (TryHandleUnitSelection())
        {
            return;
        }

        HandleSelectedAction();
    }

    private void HandleSelectedAction()
    {
        if (selectedAction == null)
        {
            return;
        }
        if (InputManager.Instance.IsMouseLeftButtonDown())
        {
            GridPosition mouseGridPosition = LevelGrid.Instance.GetGridPosition(MouseWorld.GetPosition());
            if (!selectedAction.isValidGridPosition(mouseGridPosition))
            {
                return;
            }
            if (!selectionUnit.TrySpendActionPointToTakeAction(selectedAction))
            {
                return;
            }
            SetBusy();
            selectedAction.TakeAction(mouseGridPosition, ClearBusy);
            OnActionStart?.Invoke(this, EventArgs.Empty);
        }
    }

    private void SetBusy()
    {
        isBusy = true;
        OnBusyChanged?.Invoke(this, isBusy);
    }

    private void ClearBusy()
    {
        isBusy = false;
        OnBusyChanged?.Invoke(this, isBusy);
    }

    private bool TryHandleUnitSelection()
    {
        if (InputManager.Instance.IsMouseLeftButtonDown())
        {
            Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.GetMouseScreenPosition());
            if (Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, unitLayerMask))
            {
                if (raycastHit.transform.TryGetComponent<Unit>(out Unit unit))
                {
                    if (unit == selectionUnit)
                    {
                        return false;
                    }
                    if (unit.IsEnemy())
                    {
                        return false;
                    }
                    SetSelectedUnit(unit);
                    UnitBuildingActionSystem.Instance.SetSelectedUnitBuilding(null);
                    return true;
                }
            }
        }
       
        return false;
    }

    public void SetSelectedUnit(Unit unit)
    {
        selectionUnit = unit;
        if (selectionUnit == null)
        {
            SetBaseAction(null);
        }
        else
        {
            
            SetBaseAction(selectionUnit.GetAction<MoveAction>());
        }
        OnSelectedUnitChanged?.Invoke(this, new EventArgs());
    }

    public Unit GetSelectedUnit()
    {
        
        return selectionUnit;
    }

    public void SetBaseAction(BaseAction baseAction)
    {
        selectedAction = baseAction;
        OnSelectedActionChanged?.Invoke(this, new EventArgs());
    }

    public BaseAction GetBaseAction()
    {
        return selectedAction;
    }
}
