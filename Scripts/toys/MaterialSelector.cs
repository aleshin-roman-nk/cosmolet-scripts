using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialSelector : MonoBehaviour
{
    [SerializeField] private Material[] _materials;
    
    // Start is called before the first frame update
    void Start()
    {
        if (_materials.Length == 0) return;

        var renderer = GetComponent<Renderer>();
        if (renderer == null) return;

        // Случайный материал
        Material randomMaterial = _materials[Random.Range(0, _materials.Length)];

        // Применяем ко всем частям объекта
        Material[] currentMaterials = renderer.materials;

        for (int i = 0; i < currentMaterials.Length; i++)
        {
            currentMaterials[i] = randomMaterial;
        }

        renderer.materials = currentMaterials;
    }
}
