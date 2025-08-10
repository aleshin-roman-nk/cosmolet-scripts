using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerSessionStats : MonoBehaviour
{ 
    public event Action<int> CoinAmountChanged;
    public event Action<float> DistanceChanged;
    public event Action<float> BatteryChanged;
    public event Action<int> ArmorChanged;

    private int _armor;
    private int _flyEnergy;
    private int _coins;
    private float _distance;
    
    public float TraveledDistance => _distance;
    public int SessionMoney => _coins;
    public int FlyEnergy => _flyEnergy;
    public int Armor => _armor;
    
    public void SetBattery(int battery)
    {
        _flyEnergy = battery;
        BatteryChanged?.Invoke(_flyEnergy);
    }
    
    public void SetArmor(int armor)
    {
        _armor = armor;
        ArmorChanged?.Invoke(_armor);
    }

    public void ReduceArmor(int damage)
    {
        _armor -= damage;
        if(_armor < 0) _armor = 0;
        ArmorChanged?.Invoke(_armor);
    }

    public void ReduceFlyEnergy(int byPoint)
    {
        _flyEnergy -= byPoint;
        if(_flyEnergy < 0) _flyEnergy = 0;
        BatteryChanged?.Invoke(_flyEnergy);
    }
    
    public void AddMoney(int coins)
    {
        _coins += coins;
        CoinAmountChanged?.Invoke(_coins);
    }

    public void AddFlyEnergy(int flyEnergy)
    {
        _flyEnergy += flyEnergy;
        BatteryChanged?.Invoke(_flyEnergy);
    }
    
    public void ResetSession()
    {
        _coins = 0;
        _distance = 0;
        
        CoinAmountChanged?.Invoke(_coins);
        DistanceChanged?.Invoke(_distance);
    }

    public void AddDistance(float distance)
    {
        if (!Mathf.Approximately(distance, _distance))
        {
            _distance += distance;
            DistanceChanged?.Invoke(_distance);
        }
    }
}
