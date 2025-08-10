using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobileInputSource : MonoBehaviour, IShipInputSource
{
    [SerializeField] private TouchImageHandler _touchHandlerLeft;
    [SerializeField] private TouchImageHandler _touchHandlerRight;
    [SerializeField] private TouchImageHandler _touchHandlerAbility;

    public int RightKeyCount => _touchHandlerRight != null && _touchHandlerRight.IsPressed ? 3 : 0;
    public int LeftKeyCount => _touchHandlerLeft != null && _touchHandlerLeft.IsPressed ? 3 : 0;
    public bool Ability => _touchHandlerAbility != null && _touchHandlerAbility.IsPressed;
}
