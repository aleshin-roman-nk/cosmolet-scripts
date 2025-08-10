using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPage : MonoBehaviour
{
    [SerializeField] private RankData[] ranks;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private Button continueButton;
    
    public void UpdateTraveledScores(float traveledScores)
    {
        distanceText.text = $"Distance : {traveledScores:0000}";
    }

    public void UpdateRankReward(float traveledDistance)
    {
        foreach (var rank in ranks)
        {
            rank.rankImage.gameObject.SetActive(false);
        }

        var i = getRewardPoint(traveledDistance, ranks);
        
        if(i >= 0) ranks[i].rankImage.gameObject.SetActive(true);
    }

    public void UpdateMoney(int money)
    {
        coinText.text = $"Collected : {money}";
    }
    
    private bool _continue;

    public IEnumerator ShowModalRoutine()
    {
        gameObject.SetActive(true);

        return _ShowModal();
    } 
    
    private IEnumerator _ShowModal()
    {
        _continue = false;
        
        continueButton.onClick.AddListener(onClickContinue);
        yield return new WaitUntil(() => _continue);
        continueButton.onClick.RemoveListener(onClickContinue);
        
        gameObject.SetActive(false);
    }
    
    public void ForceHide()
    {
        gameObject.SetActive(false);
    }
    
    private void onClickContinue()
    {
        _continue = true;
    }
    
    private int getRewardPoint(float currentTravel, RankData[] grades)
    {
        float distance = currentTravel;

        Array.Sort(ranks, (a, b) => a.checkPoint.CompareTo(b.checkPoint));

        var findIndex = -1;
        
        for (int i = 0; i < grades.Length; i++)
        {
            if (distance < grades[i].checkPoint)
            {
                findIndex = i - 1;
                return findIndex;
            }
        }
        findIndex = grades.Length - 1;
        return findIndex;
    }
}

[System.Serializable]
public class RankData
{
    public float checkPoint;
    public RectTransform rankImage;
}