using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    private Image _fadingImage;

    public bool isFaded { get; private set; } = false;

    private void Awake()
    {
        _fadingImage = GetComponent<Image>();
    }

    public void FadeIn(float duration, Action callback)
    {
        StartCoroutine(fadeIn(1, 0, duration, callback));
    }

    public void FadeOut(float duration, Action callback)
    {
        StartCoroutine(fadeIn(0, 1, duration, callback));
    }

    public void ScreenOff()
    {
        isFaded = true;
        Color color = _fadingImage.color;
        color.a = 1;
        _fadingImage.color = color;
    }
    
    public void ScreenOn()
    {
        isFaded = true;
        Color color = _fadingImage.color;
        color.a = 0;
        _fadingImage.color = color;
    }
    
    private bool isAnimating = false;
    
    private IEnumerator fadeIn(float fFrom, float fTo, float duration, Action callback)
    {
        if(isAnimating) yield break;
        
        isAnimating = true;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            float currentValue = Mathf.Lerp(fFrom, fTo, t);

            Color color = _fadingImage.color;
            color.a = Mathf.Clamp01(currentValue); // Ограничиваем значение от 0 до 1
            _fadingImage.color = color;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        isAnimating = false;

        callback?.Invoke();
    }
    
    
    
}
