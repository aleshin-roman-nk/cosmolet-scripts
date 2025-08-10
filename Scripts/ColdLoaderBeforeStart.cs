using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColdLoaderBeforeStart : MonoBehaviour
{
    [SerializeField] private RectTransform loadingPanel;
    [SerializeField] private LoaderAnimation _loadingAnimation;
    [SerializeField] private LevelGenerator _levelGenerator;
    
    public void ColdLoad(Action loadCompletedAction)
    {
        gameObject.SetActive(true);
        loadingPanel.gameObject.SetActive(true);

        StartCoroutine(coldStart(loadCompletedAction));
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
    
    private IEnumerator coldStart(Action loadCompletedAction)
    {
        yield return StartCoroutine(_levelGenerator.Build());
        yield return null;
        loadingPanel.gameObject.SetActive(false);
        yield return null;
        gameObject.SetActive(false);
        loadCompletedAction?.Invoke();
    }
}
