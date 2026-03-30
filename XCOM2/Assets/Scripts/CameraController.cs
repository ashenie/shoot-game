using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera cinemachineVirtualCamera;
    private CinemachineTransposer cinemachineTransposer;
    private Vector3 targetFollowOffset;
    private void Start()
    {
        cinemachineTransposer = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineTransposer>();
        targetFollowOffset = cinemachineTransposer.m_FollowOffset;
    }

    private void Update()
    {
        //位置移动
        HandleMove();
        //角度旋转
        HandleRotate();
        //缩放，改变lens种Vertical FOV或Body种Follow Offset中Y
        HandleZoom();
        
        
    }

    private void HandleMove()
    {
        Vector3 inputMoveDirection = InputManager.Instance.GetMoveDirection();
        

        float moveSpeed = 8f;
        Vector3 moveDirection = inputMoveDirection.z * transform.forward + inputMoveDirection.x * transform.right;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }
    private void HandleRotate()
    {
        Vector3 inputRotateDirection = new Vector3(0, 0, 0);
        
        inputRotateDirection.y=InputManager.Instance.GetRotateNumber();

        float rotateSpeed = 100f;
        transform.eulerAngles += inputRotateDirection * rotateSpeed * Time.deltaTime;
    }

    private void HandleZoom()
    {
        targetFollowOffset = cinemachineTransposer.m_FollowOffset;
        float zoomAmountIncrease = 1f;
        targetFollowOffset.y += InputManager.Instance.GetCameraZoomAmount()*zoomAmountIncrease;
        float zoomSpeed = 5f;
        cinemachineTransposer.m_FollowOffset = Vector3.Lerp(cinemachineTransposer.m_FollowOffset, targetFollowOffset, zoomSpeed * Time.deltaTime);
    }
}
