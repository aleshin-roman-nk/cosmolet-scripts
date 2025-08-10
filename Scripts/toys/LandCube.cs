using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LandCube : MonoBehaviour
{
    [SerializeField] private MeshFilter _meshFilter;
    [SerializeField] private MeshRenderer _meshRenderer;

    public MeshFilter MeshFilter => _meshFilter;
    public MeshRenderer MeshRenderer => _meshRenderer;
    
    private void Awake()
    {
        // Safety fallback (опционально)
        if (_meshFilter == null)
            _meshFilter = GetComponentInChildren<MeshFilter>();
        if (_meshRenderer == null)
            _meshRenderer = GetComponentInChildren<MeshRenderer>();
    }
}
