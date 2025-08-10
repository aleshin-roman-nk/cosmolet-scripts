using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeSlowDownAbility: ShipAbilityBase
{
    [SerializeField] private float SlowDownFactor = 0.5f;
    
    protected override void StartAbility()
    {
        Target.ChangeSlowDown(SlowDownFactor);
    }

    protected override void FinishAbility()
    {
        Target.ResetSlowDown();
    }
}
