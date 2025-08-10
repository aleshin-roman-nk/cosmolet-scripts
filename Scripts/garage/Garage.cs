using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Serialization;
using UnityEngine.UI;

/*
 * private Button startGameButton
 * 1. If a ship is paid - button : start game
 * 2. If a ship is not paid, and it has money enough - button : pay ship
 * 3. If a ship is not paid, and it does not have money enough - button : no money
 */
public class Garage : MonoBehaviour
{
    [SerializeField] private AdvController _adv;
    [SerializeField] private Bank bank;
    [SerializeField] private GaragePage  _garagePage;
    [SerializeField] private ScreenFader _screenFader;
    [SerializeField] private Transform shipBasePoint;
    
    public event Action<ShipPlayDataDto> Exit;
    
//    private GarageStateData _garageState;
    private GarageData _garageData;
    
    private GarageRepo garageRepo = new GarageRepo();

//    private List<CosmoShipData> allShipConfigs = new();
    private CosmoShipBase currentShipView;
    private CosmoShipData currentShipData = null;
    
    private SoundManager _soundManager = null;
    
    private bool initalized = false;
    private async Task _initAsync()
    {
        if(initalized) return;
        
        _soundManager ??= FindFirstObjectByType<SoundManager>();
        
        _garagePage.OnPlayButtonClicked += GaragePageOnPlayButtonClicked;
        _garagePage.OnPayShipButtonClicked += GaragePageOnPayShipButtonClicked;
        _garagePage.OnShipSelectedButtonClicked += GaragePageOnShipSelectedButtonClicked;
        _garagePage.OnRepairButtonClicked += GaragePageOnOnRepairButtonClicked;
        _garagePage.PlayRewardAdv += GaragePageOnPlayRewardAdv;
        
        _garageData = await garageRepo.LoadPaidShips();
        
        bank.SetCoins(_garageData.garageData.coins);
        bank.SetArmor(_garageData.garageData.armor);
        bank.SetFlyEnergy(_garageData.garageData.flyEnergy);
        
        initalized = true;
    }

    private void GaragePageOnOnRepairButtonClicked()
    {
        var ship = _garageData.garageData.shipStates.First(x => x.shipID == currentShipData.ShipId);
        
        if (!ship.isPaid) return;
        if (ship.isFixed) return;
        
        if(!bank.TrySpendCoins(currentShipData.shipState.RepairPrice)) return;
        
        _garageData.garageData.coins = bank.Coins;
        ship.isFixed = true;
        garageRepo.SavePaidShips(_garageData.garageData);

        _garagePage.UpdateAvatars(_garageData.allShipConfigs.ToArray(),    
            _garageData.garageData.shipStates.ToArray());
        
        _garagePage.UpdateStartingButtonState(StartingButton.StartingButtonMode.canPlay);
    }

    private void GaragePageOnPlayRewardAdv()
    {
         _adv.ShowAdvRewarded(() =>
         {
             bank.AddArmor(1);
             bank.AddFlyEnergy(6);
             
             _garageData.garageData.armor = bank.ArmorContainer;
             _garageData.garageData.flyEnergy = bank.FlyEnergyContainer;
             garageRepo.SavePaidShips(_garageData.garageData);
         });
    }

    private void GaragePageOnShipSelectedButtonClicked(string obj)
    {
        putShip(obj);
    }

    private void GaragePageOnPayShipButtonClicked()
    {
        payShip(currentShipData.ShipId);
    }

    private void GaragePageOnPlayButtonClicked()
    {
        if (!initalized || currentShipData == null)
        {
            Debug.LogWarning("🚫 Игрок слишком рано нажал START. Корабль ещё не загружен.");
            return;
        }
        StartCoroutine(exitGarage());
    }

    private IEnumerator exitGarage()
    {
        var playData = new ShipPlayDataDto(
            currentShipData.ShipPrefabReference,
            currentShipData.shipState, 
            bank.GainPossibleArmor(currentShipData.shipState.Armor),
            //bank.GetFlyEnergy());
            100);
        
        _garageData.garageData.armor = bank.ArmorContainer;
        _garageData.garageData.flyEnergy = bank.FlyEnergyContainer;
        var ship = _garageData.garageData.shipStates.First(x => x.shipID == currentShipData.ShipId);
        ship.isFixed = false;
        garageRepo.SavePaidShips(_garageData.garageData);
        
        //_soundManager.PlayEffect("exit-garage");

        //yield return new WaitForSeconds(2.3f);
        yield return null;
        
        gameObject.SetActive(false);
        _garagePage.Hide();
        
        Exit?.Invoke(playData);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        _garagePage.gameObject.SetActive(false);
    }
    
    public void Enter()
    {
        gameObject.SetActive(true);
        
        _adv.ShowAdvInterstitial(() => _ = AfterInterstitialAsync());
    }
    
    private async Task AfterInterstitialAsync()
    {
        _garagePage.Show();
        
        await _initAsync();
        
        await putShip(_garageData.garageData.selectedShipID);
        
        _garagePage.UpdateAvatars(_garageData.allShipConfigs.ToArray(), 
            _garageData.garageData.shipStates.ToArray());
       
        _garageData.garageData.coins = bank.Coins;
        garageRepo.SavePaidShips(_garageData.garageData);
    }
    
    private async Task putShip(string shipID)
    {
        if(currentShipData != null && currentShipData.ShipId == shipID)
        {
            updateStartingButton(_garageData.garageData.shipStates.First(x => x.shipID == shipID));
            return;
        };
        
        currentShipData = _garageData.allShipConfigs.FirstOrDefault(x => x.ShipId == shipID);
        
        if(currentShipData == null) throw new ArgumentException($"No ship with that ID {shipID}");

        _garageData.garageData.selectedShipID = currentShipData.ShipId;
        garageRepo.SavePaidShips(_garageData.garageData);
        
        if (currentShipView != null)
        {
            Addressables.ReleaseInstance(currentShipView.gameObject);
        }
        
        var go = await currentShipData.ShipPrefabReference.InstantiateAsync(shipBasePoint).Task;
        
        currentShipView = go.GetComponent<CosmoShipBase>();
        currentShipView.transform.rotation = shipBasePoint.rotation;
        
        _garagePage.UpdateShipModel(currentShipData.ShipId);
        _garagePage.UpdateShipPrice(currentShipData.shipState.Price);
        
        updateStartingButton(_garageData.garageData.shipStates.First(x => x.shipID == shipID));
    }

    private void updateStartingButton(ShipStateData shipStateData)
    {
        switch (shipStateData.isPaid)
        {
            case true when shipStateData.isFixed:
                _garagePage.UpdateStartingButtonState(StartingButton.StartingButtonMode.canPlay);
                break;
            case true when !shipStateData.isFixed:
                _garagePage.UpdateStartingButtonState(StartingButton.StartingButtonMode.fixingRequired);
                break;
            default:
            {
                _garagePage.UpdateStartingButtonState(bank.HasCoins(currentShipData.shipState.Price)
                    ? StartingButton.StartingButtonMode.canPay
                    : StartingButton.StartingButtonMode.noMoney);
                break;
            }
        }
    }
    
    private void payShip(string shipID)
    {
        var ship = _garageData.garageData.shipStates.First(x => x.shipID == shipID);
        
        if (ship.isPaid) return;
        
        if(!bank.TrySpendCoins(currentShipData.shipState.Price)) return;
        
        _garageData.garageData.coins = bank.Coins;
        ship.isPaid = true;
        garageRepo.SavePaidShips(_garageData.garageData);

        _garagePage.UpdateAvatars(_garageData.allShipConfigs.ToArray(),    
            _garageData.garageData.shipStates.ToArray());
        
        _garagePage.UpdateStartingButtonState(StartingButton.StartingButtonMode.canPlay);
    }
}