using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Serialization;

public class GarageRepo
{
    public void SavePaidShips(GarageStateData garageState)
    {
        string path = Application.persistentDataPath + "/paid-ships.json";
        string json = JsonUtility.ToJson(garageState, true);
        File.WriteAllText(path, json);
    }

    public async Task<GarageData> LoadPaidShips()
    {
        var handle = Addressables.LoadAssetsAsync<CosmoShipData>("ship_data");
        var result = await handle.Task;
        
        var resData = new GarageData();
        resData.allShipConfigs.AddRange(result);
        
        string path = Application.persistentDataPath + "/paid-ships.json";
        if (!File.Exists(path))
        {
            var res = new GarageStateData
            {
                shipStates = resData.allShipConfigs.Select(ship => new ShipStateData
                                         {
                                             isFixed = true, 
                                             isPaid = ship.shipState.Price == 0 ? true : false,
                                             shipID = ship.ShipId
                                         }).ToList(),
                selectedShipID = resData.allShipConfigs.First(x => x.shipState.Price == 0).ShipId,
                coins = 0,
                armor = 1,
                flyEnergy = 100
            };

            SavePaidShips(res);

            resData.garageData = res;
            
            return resData;
        }
        
        string json = await File.ReadAllTextAsync(path);
        resData.garageData = JsonUtility.FromJson<GarageStateData>(json);
        
        return resData;
    }
}

public class GarageData
{
    public List<CosmoShipData> allShipConfigs = new();
    public GarageStateData garageData;
}

[System.Serializable]
public class GarageStateData
{
    public List<ShipStateData> shipStates;
    public string selectedShipID;
    public int coins;
    public int armor;
    public int flyEnergy;
}

[System.Serializable]
public class ShipStateData
{
    public string shipID;
    public bool isFixed;
    public bool isPaid;
}