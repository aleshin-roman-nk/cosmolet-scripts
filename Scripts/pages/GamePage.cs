using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GamePage : MonoBehaviour
{
    [SerializeField] private PlayerSessionStats playerSessionStats;
    [SerializeField] private LevelGenerator levelGenerator;
    
    [SerializeField] private TextMeshProUGUI armorText;
    [SerializeField] private TextMeshProUGUI coinText;
//    [SerializeField] private RectTransform mobilePanel;
    
    [SerializeField] private TextMeshProUGUI traveledText;
    [SerializeField] private TextMeshProUGUI levelNameText;

    [SerializeField] private TextMeshProUGUI flyEnergyText;
    
    [SerializeField] private int lowBatteryWarningLeve = 3;
    
    private void Start()
    {
        playerSessionStats.CoinAmountChanged += OnCoinAmountChanged;
        playerSessionStats.DistanceChanged += DistanceChanged;
        playerSessionStats.BatteryChanged += BatteryChanged;
        levelGenerator.OnLevelChanged += LevelChanged;
        playerSessionStats.ArmorChanged += ArmorChanged;
    }

    private void ArmorChanged(int obj)
    {
        armorText.text = obj.ToString();
    }

    private void LevelChanged(int obj)
    {
        levelNameText.text = $"{obj}";
    }

    private void BatteryChanged(float obj)
    {
        flyEnergyText.text = $"{obj:000}%";
    }

    private void DistanceChanged(float traveled)
    {
        traveledText.text = $"{traveled:00000}m";
    }

    private void OnCoinAmountChanged(int coins)
    {
        coinText.text = $"${coins:0000000}";
    }
    
    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
