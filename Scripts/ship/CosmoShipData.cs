using System.Collections;
using System.Collections.Generic;
using ship;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "ShipConfig", menuName = "Ships/ShipConfig")]
public class CosmoShipData : ScriptableObject
{
    [SerializeField] private string _shipId;
    [SerializeField] private Sprite _shipAvatar;
    [SerializeField] private AssetReferenceGameObject _shipPrefabReference;
    
    [SerializeField] private ShipStates _shipState;
    
    public string ShipId => _shipId;
    public Sprite ShipAvatar => _shipAvatar;
    public AssetReferenceGameObject ShipPrefabReference => _shipPrefabReference;
    public ShipStates shipState => _shipState;
}
