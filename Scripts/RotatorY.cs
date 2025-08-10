using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatorY : MonoBehaviour
{
    [SerializeField] private float _multiplier;
    void Update()
    {
        gameObject.transform.Rotate(Vector3.forward, Time.deltaTime * _multiplier,Space.Self);
    }
}
