using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YG;
using YG.Insides;

public class AdvController : MonoBehaviour
{
    private bool _isAdvShow;

    private void Awake()
    {
        YG2.onRewardAdv += OnRewardAdv;
        YG2.onCloseAnyAdv += OnCloseAnyAdv;
    }
    
    private void OnCloseAnyAdv()
    {
        _isAdvShow = false;
    }

    private void OnRewardAdv(string obj)
    {
        _isAdvShow = false;
    }
    
    public void ShowAdvInterstitial(Action callback)
    {
        StartCoroutine(startAdvInterstitial(callback));
    }

    public void ShowAdvRewarded(Action callback)
    {
        YG2.RewardedAdvShow("coins", callback);
    }

    // public void ShowAdvRewarded(int coins)
    // {
    //     YG2.RewardedAdvShow("coins", () =>
    //     {
    //         bankMock.AddCoins(coins);
    //     });
    // }
    
    private IEnumerator startAdvInterstitial(Action callback)
    {
        _isAdvShow = true;
        
        YGInsides.ResetTimerInterAdv();
        YG2.InterstitialAdvShow();
        
        yield return new WaitWhile(() => _isAdvShow);
        
        callback?.Invoke();
    }
}
