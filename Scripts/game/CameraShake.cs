using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public float shakeAmount = 0.1f;  // Сила встряски
    public float shakeDuration = 0.5f;  // Длительность встряски

    private Vector3 originalPosition;  // Исходная позиция камеры
    private bool isShaking = false;    // Флаг для отслеживания встряски

    private void Start()
    {
        originalPosition = transform.position;  // Сохраняем исходную позицию камеры
    }

    public void TriggerShake()
    {
        if (!isShaking)
        {
            StartCoroutine(Shake());
        }
    }

    private IEnumerator Shake()
    {
        isShaking = true;

        float elapsed = 0f;
        
        while (elapsed < shakeDuration)
        {
            // Генерация случайного смещения
            Vector3 shakeOffset = new Vector3(
                Random.Range(-shakeAmount, shakeAmount),
                Random.Range(-shakeAmount, shakeAmount),
                Random.Range(-shakeAmount, shakeAmount)
            );

            // Применяем смещение к позиции камеры
            //transform.position = originalPosition + shakeOffset;
            transform.position = transform.position + shakeOffset;

            // Увеличиваем время, прошедшее с начала встряски
            elapsed += Time.deltaTime;

            // Пауза перед следующим кадром
            yield return null;
        }

        // Возвращаем камеру в исходное положение после встряски
        //transform.position = originalPosition;

        isShaking = false;
    }
}
