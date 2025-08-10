using UnityEngine;

public class Rotator : MonoBehaviour
{
    private void Update()
    {
     gameObject.transform.Rotate(Vector3.right, Time.deltaTime * 30f);   
    }
}
