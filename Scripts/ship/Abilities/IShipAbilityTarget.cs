using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IShipAbilityTarget
{
    void ChangeSlowDown(float slowDownFactor);
    void ResetSlowDown();
}
