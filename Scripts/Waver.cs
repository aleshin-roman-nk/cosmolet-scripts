using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waver : MonoBehaviour
{
    [SerializeField] private Transform _thundersCurrentPosition;
    private float _timer;

    void Update()
    {
        _timer += Time.deltaTime;
        Wave();
    }

    [ContextMenu("Wave")]
    private void Wave()
    {
        gameObject.transform.position = _thundersCurrentPosition.position + new Vector3(0,0.01f,0) * Mathf.Cos(_timer*30);
    }
}