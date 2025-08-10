using System.Collections;
using System.Collections.Generic;
using ship;
using UnityEngine;
using UnityEngine.AddressableAssets;

public readonly struct ShipPlayDataDto
{
    public readonly AssetReferenceGameObject cosmoShipAssetReference;
    public readonly int armor;
    public readonly int flyingEnergy;
    public readonly ShipStates shipState;
    
    public ShipPlayDataDto(AssetReferenceGameObject cosmoShipAssetReference, ShipStates shipState, int armor, int flyingEnergy)
    {
        this.cosmoShipAssetReference = cosmoShipAssetReference;
        this.armor = armor;
        this.flyingEnergy = flyingEnergy;
        this.shipState = shipState;
    }
}

/*
 * I think better "public readonly AssetReferenceGameObject cosmoShipAssetReference;" should be "CosmoShipBase" instead of "AssetReferenceGameObject" to pass into game
 * Make middle class, that is responsible to load scene objects before gaming
 * Or it should be loaded in garage and passed further
 * 
 */