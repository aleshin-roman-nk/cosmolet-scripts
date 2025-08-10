using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HangarCamera : MonoBehaviour
{
    [SerializeField] private Transform target; // Космолет
    public float rotationSpeed = 5f;
    public float autoRotationSpeedY = 1f;
    public float zoomSpeed = 2f;
    public float minZoom = 3f;
    public float maxZoom = 10f;

    private float distance = 5f;
    private float angleX = 0f;
    private float angleY = 15f;

    void Start()
    {
        distance = Vector3.Distance(transform.position, target.position);
    }

    private bool _autoRotatingY = true;
    
    // void Update()
    // {
    //     // Вращение только при зажатой ЛКМ
    //     if (Input.GetMouseButton(0)) // ЛКМ
    //     {
    //         angleX += Input.GetAxis("Mouse X") * rotationSpeed;
    //         angleY -= Input.GetAxis("Mouse Y") * rotationSpeed;
    //         angleY = Mathf.Clamp(angleY, 5f, 60f); // Ограничение угла
    //     }
    //
    //     // Зум колесиком
    //     float scroll = Input.GetAxis("Mouse ScrollWheel");
    //     distance -= scroll * zoomSpeed;
    //     distance = Mathf.Clamp(distance, minZoom, maxZoom);
    //
    //     // Позиция камеры
    //     Quaternion rotation = Quaternion.Euler(angleY, angleX, 0);
    //     Vector3 position = target.position - (rotation * Vector3.forward * distance);
    //     
    //     transform.position = position;
    //     transform.LookAt(target);
    // }

    void Update()
    {
// Вращение только при зажатой ЛКМ
        if (Input.GetMouseButton(0)) // ЛКМ
        {
            angleX += Input.GetAxis("Mouse X") * rotationSpeed;
            angleY -= Input.GetAxis("Mouse Y") * rotationSpeed;

            // Ограничение по оси Y, чтобы не перевернуться
            angleY = Mathf.Clamp(angleY, -85f, 85f); // Ограничиваем угол по Y от -85 до 85 градусов

            // Обработка переполнений угла по оси X
            if (angleX > 360f) angleX -= 360f;
            else if (angleX < 0f) angleX += 360f;

            _autoRotatingY = false;
            if(waitingCoroutine != null)
            {
                StopCoroutine(waitingCoroutine);
                waitingCoroutine = null;
            }
            
            waitingCoroutine = StartCoroutine(startAutoRotating());
        }

        // Зум колесиком
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, minZoom, maxZoom);

        if(_autoRotatingY) angleX += autoRotationSpeedY * Time.deltaTime;
        
        // Позиция камеры
        Quaternion rotation = Quaternion.Euler(angleY, angleX, 0);
        Vector3 position = target.position - (rotation * Vector3.forward * distance);

        transform.position = position;
        transform.LookAt(target);
    }
    
    Coroutine waitingCoroutine = null;
    
    private IEnumerator startAutoRotating()
    {
        yield return new WaitForSeconds(2f);
        _autoRotatingY = true;

        waitingCoroutine = null;
    }
}
