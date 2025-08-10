using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatorZ : MonoBehaviour
{
    void Update()
    {
        gameObject.transform.Rotate(Vector3.up, Time.deltaTime * 30f,Space.Self);   
    }
}
