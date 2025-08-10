using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DesktopInputSource : MonoBehaviour, IShipInputSource
{
    // Update is called once per frame
    void Update()
    {
        RightKeyCount = 0;
        LeftKeyCount = 0;
        
        if (Input.GetKey(KeyCode.D)) RightKeyCount = 3;
        if (Input.GetKey(KeyCode.A)) LeftKeyCount = 3;
        
        Ability = Input.GetKey(KeyCode.Space);
    }

    public int RightKeyCount { get; private set; }
    public int LeftKeyCount { get; private set; }
    public bool Ability { get; private set; }
}
