using System.Collections;
using UnityEngine;

public class LoaderAnimation : MonoBehaviour
{
    [SerializeField] private float _multiplier = 45f;
    private Coroutine _rotationCoroutine;

    public void OnEnable()
    {
        _rotationCoroutine = StartCoroutine(RotateAnimation());
    }

    public IEnumerator RotateAnimation()
    {
        while (true)
        {
            transform.Rotate(Vector3.forward, Time.deltaTime * _multiplier, Space.Self);
            yield return null;
        }
        
        // transform.Rotate(Vector3.forward, Time.deltaTime * _multiplier, Space.Self);
        // yield return null;
    }

    private void OnDisable()
    {
        if (_rotationCoroutine != null)
        {
            StopCoroutine(_rotationCoroutine);
        }
    }
    
}