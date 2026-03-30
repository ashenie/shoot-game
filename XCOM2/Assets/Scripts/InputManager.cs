using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public Vector2 GetMouseScreenPosition()
    {
        return Input.mousePosition;
    }

    public bool IsMouseLeftButtonDown()
    {
        return Input.GetMouseButtonDown(0);
    }

    public Vector2 GetMouseScrollDelta()
    {
        return Input.mouseScrollDelta;
    }

    public Vector3 GetMoveDirection()
    {
        Vector3 inputMoveDirection = new Vector3(0, 0, 0);
        
        float moveChangNumber = 1f;
        
        if (Input.GetKey(KeyCode.W))
        {
            inputMoveDirection.z += moveChangNumber;
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputMoveDirection.z -= moveChangNumber;
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputMoveDirection.x -= moveChangNumber;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputMoveDirection.x += moveChangNumber;
        }

        return inputMoveDirection;
    }

    public float GetRotateNumber()
    {
        float rotateChangNumber = 1f;
        if (Input.GetKey(KeyCode.Q))
        {
            return rotateChangNumber;
        }
        if (Input.GetKey(KeyCode.E))
        {
            return -rotateChangNumber;
        }
        return 0;
    }

    public float GetCameraZoomAmount()
    {
        float zoomAmount = 0f;
        if (Input.mouseScrollDelta.y > 0)
        {
            zoomAmount += 1;
        }
        if (Input.mouseScrollDelta.y < 0)
        {
            zoomAmount -= 1;
        }
        return zoomAmount;
    }

}
