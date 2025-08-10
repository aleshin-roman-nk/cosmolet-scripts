using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class Bank : MonoBehaviour
{ 
    private int _coins = 0;
    private int _armor = 0;
    private int _flyEnergy = 0;
    
    public int ArmorContainer => _armor;
    public int FlyEnergyContainer => _flyEnergy;
    public int Coins => _coins;
    
    public event Action<int> CoinAmountChanged;
    public event Action<int> ArmorChanged;
    public event Action<int> FlyEnergyChanged;

    public void AddFlyEnergy(int amount)
    {
        _flyEnergy += amount;
        if (_flyEnergy > 100) _flyEnergy = 100;
        FlyEnergyChanged?.Invoke(_flyEnergy);
    }

    public int GetFlyEnergy()
    {
        var res = _flyEnergy;
        _flyEnergy = 0;
        FlyEnergyChanged?.Invoke(_flyEnergy);
        return res;
    }

    public void SetFlyEnergy(int amount)
    {
        _flyEnergy = amount;
        FlyEnergyChanged?.Invoke(_flyEnergy);
    }
    
    public void SetCoins(int coins)
    {
        _coins = coins;
        CoinAmountChanged?.Invoke(_coins);
    }

    public void SetArmor(int shieldEnergy)
    {
        _armor = shieldEnergy;
        ArmorChanged?.Invoke(_armor);
    }
    
    public void AddCoins(int coins)
    {
        _coins += coins;
        CoinAmountChanged?.Invoke(_coins);
    }

    public void AddArmor(int shieldPoints)
    {
        _armor += shieldPoints;
        ArmorChanged?.Invoke(_armor);
    }
    
    public bool HasCoins(int coins)
    {
        return _coins >= coins;
    }
    
    public bool TrySpendCoins(int coins)
    {
        if (HasCoins(coins))
        {
            _coins -= coins;
            CoinAmountChanged?.Invoke(_coins);
            return true;
        }
        else
        {
            return false;
        }
    }

    public int GainPossibleArmor(int requiredArmor)
    {
        int possibleArmor = Mathf.Min(requiredArmor, _armor);
        _armor -= possibleArmor;
        ArmorChanged?.Invoke(_armor);
        
        return possibleArmor;
    }
}
