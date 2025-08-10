using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SectionManager : MonoBehaviour
{
    [SerializeField] private Game _gameSection;
    [SerializeField] private Garage _garageSection;
    [SerializeField] private ColdLoaderBeforeStart coldLoader;
    
    private CosmoShipData _cosmoShipData;

    private void Start()
    {
        _garageSection.Hide();
        _gameSection.Hide();
        coldLoader.Hide();
        
        _garageSection.Exit += GarageSectionOnExit;
        _gameSection.Exit += GameSectionOnExit;
        
        coldLoader.ColdLoad( loadCompletedAction: () => _garageSection.Enter());
    }
    
    private void GameSectionOnExit()
    {
        _garageSection.Enter();
    }

    private void GarageSectionOnExit(ShipPlayDataDto obj)
    {
        _ = _gameSection.Enter(obj);
    }
}
