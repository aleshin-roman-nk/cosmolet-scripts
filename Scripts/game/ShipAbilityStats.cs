using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipAbilityStats : MonoBehaviour
{
    public event Action<AbilityPhase, float> CoolDownStateChanged;

    public void SetAbilityState(AbilityPhase phase, float time)
    {
        CoolDownStateChanged?.Invoke(phase, time);
    }
}
