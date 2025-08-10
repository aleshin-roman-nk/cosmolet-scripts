using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IShipInputSource
{
    int RightKeyCount { get; }
    int LeftKeyCount { get; }
    bool Ability { get; }
}