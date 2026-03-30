using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour, Interactable
{
    //public event EventHandler onDoorOpened;

    [SerializeField] bool isOpen;

    private GridPosition gridPosition;
    private Animator animator;
    private Action onInteractionComplete;
    private float timer;
    private bool isActive;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        isActive = false;
    }

    private void Start()
    {
        gridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        LevelGrid.Instance.SetInteractableAtGridPosition(gridPosition, this);
        WarOfFogManager.Instance.SetIsObstractGridPosition(gridPosition, true);
        if (isOpen)
        {
            OpenDoor();
        }
        else
        {
            CloseDoor();
        }
    }

    private void Update()
    {
        if (!isActive)
        {
            return;
        }
        timer-=Time.deltaTime;
        if (timer <= 0)
        {
            isActive = false;
            onInteractionComplete();
        }

    }

    public void Interact(Action onInteractionComplete)
    {
        this.onInteractionComplete = onInteractionComplete;
        isActive = true;
        timer = 0.5f;
        if(isOpen)
        {
            CloseDoor();
        }
        else
        {
            OpenDoor();
        }
    }

    public void OpenDoor()
    {

        isOpen = true;
        animator.SetBool("IsOpen",isOpen);
        Pathfinding.Instance.SetIsWalkableGridPosition(gridPosition, true);
        WarOfFogManager.Instance.SetIsObstractGridPosition(gridPosition, false);
        //onDoorOpened?.Invoke(this, EventArgs.Empty);
    }

    public void CloseDoor()
    {
        isOpen = false;
        animator.SetBool("IsOpen", isOpen);
        Pathfinding.Instance.SetIsWalkableGridPosition(gridPosition, false);
        WarOfFogManager.Instance.SetIsObstractGridPosition(gridPosition, true);
    }
}
