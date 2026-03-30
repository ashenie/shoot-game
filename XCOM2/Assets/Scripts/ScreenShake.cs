using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance;
    private CinemachineImpulseSource cinemachineImpulseSource;

    private void Awake()
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
        Instance = this;
    }

    public void Shake(float deltaTime = 1.0f)
    {
        cinemachineImpulseSource.GenerateImpulse(deltaTime);
    }
}
