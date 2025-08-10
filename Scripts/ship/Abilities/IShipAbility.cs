using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IShipAbility
{
    void Activate();
    void AttachTarget(IShipAbilityTarget target);
    event Action<AbilityPhase, float> CoolDownChanged;
}

public enum AbilityPhase
{
    Ready,
    Active,
    Cooldown
}