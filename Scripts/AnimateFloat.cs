using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimateFloat
{
	public Action<float> OnAnimationStep;
	public Action OnAnimationComplete;

	private bool isAnimating;

	public bool IsAnimating => isAnimating;

	public IEnumerator Animate(float a, float b, float duration)
	{
		isAnimating = true;
		float elapsedTime = 0f;

		while (elapsedTime < duration)
		{
			float t = elapsedTime / duration;
			float currentValue = Mathf.Lerp(a, b, t);

			OnAnimationStep?.Invoke(currentValue);

			elapsedTime += Time.deltaTime;
			yield return null;
		}

		OnAnimationStep?.Invoke(b); // √арантируем, что значение дойдет до конечного
		isAnimating = false;
		OnAnimationComplete?.Invoke(); // ћожно добавить завершение
	}
}
