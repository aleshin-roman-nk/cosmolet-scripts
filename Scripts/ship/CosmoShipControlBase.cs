using System;
using ship;
using UnityEngine;
using UnityEngine.Serialization;

public class CosmoShipControlBase: MonoBehaviour
{
    private float maxTilt;
    private float maxLateralSpeed;
    private float tiltSpeed;
    private float[] turnLevels;

    public float CurrentTilt { get; private set; } = 0;
    public float CurrentLateralSpeed { get; private set; }

    public event Action AbilitiHasRun; 
    
    private bool Paused { get; set; } = false;
    
    private IShipInputSource inputSource;
    
    private void Awake()
    {
        inputSource = FindAnyObjectByType<InputHost>()?.InputSource;
        if (inputSource == null)
            Debug.LogError("Input source not found");
    }
    
    public void SetProperties(ShipStates data)
    {
        maxTilt = data.MaxTilt;
        maxLateralSpeed = data.MaxLateralSpeed;
        tiltSpeed = data.TiltSpeed;
        turnLevels = data.TurnLevels;
    }
    
    public void ProcessInput(bool freezeInput)
    {
        if (Paused)  return;
        
        float targetRotation = 0f;

        if(inputSource.Ability) AbilitiHasRun?.Invoke();
        
        if (!freezeInput)
        {
            // Determine the target rotation based on the number of keys pressed
            if (inputSource.RightKeyCount > 0)
            {
                targetRotation = turnLevels[inputSource.RightKeyCount - 1] * maxTilt;
            }
            if (inputSource.LeftKeyCount > 0)
            {
                targetRotation = -turnLevels[inputSource.LeftKeyCount - 1] * maxTilt;
            }            
        }
        
        CurrentTilt = Mathf.MoveTowards(CurrentTilt, targetRotation, tiltSpeed * Time.deltaTime);
        //CurrentLateralSpeed = maxLateralSpeed * Mathf.Pow(CurrentTilt / maxTilt, 2) * Mathf.Sign(CurrentTilt);

        CurrentLateralSpeed = Mathf.Lerp(-maxLateralSpeed, maxLateralSpeed, Mathf.InverseLerp(-maxTilt, maxTilt, CurrentTilt));
    }
}