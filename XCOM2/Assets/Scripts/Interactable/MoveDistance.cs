using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class MoveDistance : MonoBehaviour, Interactable
{
    private int moveDistance = 1;
    private GridPosition gridPosition;

    private Action onInteractionComplete;
    private float timer;
    private bool isActive;

    private void Start()
    {
        gridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        LevelGrid.Instance.SetInteractableAtGridPosition(gridPosition, this);
    }

    private void Update()
    {
        if (!isActive)
        {
            return;
        }
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            isActive = false;
            onInteractionComplete();
            LevelGrid.Instance.RemoveInteractableAtGridPosition(gridPosition);
            Destroy(gameObject);
        }

    }

    public void Interact(Action onInteractionComplete)
    {
        this.onInteractionComplete = onInteractionComplete;
        isActive = true;
        timer = 0.5f;
        UnitActionSystem.Instance.GetSelectedUnit().AddCurrentMoveDistance(moveDistance);
    }
}
