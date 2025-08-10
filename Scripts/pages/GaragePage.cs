using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GaragePage : MonoBehaviour
{
    [SerializeField] private Bank _bank;
    
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI batteryText;
    [SerializeField] private TextMeshProUGUI armorText;
    
    [SerializeField] private RectTransform shipAvatarsContainer;
    [SerializeField] private TextMeshProUGUI shipModelText;
    [SerializeField] private TextMeshProUGUI shipPriceText;
    [SerializeField] private StartingButton startingButton;
    [SerializeField] private ShipAvatar buttonPrefab;

    [SerializeField] private Button playRewardAdvButton;
    
    public event Action OnPlayButtonClicked;
    public event Action OnPayShipButtonClicked;
    public event Action OnRepairButtonClicked;
    public event Action<string> OnShipSelectedButtonClicked;
    public event Action PlayRewardAdv;
    
    private List<ShipAvatar> shipAvatars = new List<ShipAvatar>();
    
    private void OnEnable()
    {
        startingButton.Play += onPlayButton;
        startingButton.PayShip += onPayShipButton;
        startingButton.Repair += onRepairClicked;
        playRewardAdvButton.onClick.AddListener(() =>
        {
            PlayRewardAdv?.Invoke();
        });
        
        _bank.CoinAmountChanged += OnCoinAmountChanged;
        _bank.ArmorChanged += OnArmorChanged;
        _bank.FlyEnergyChanged += OnFlyEnergyChanged;
    }

    private void onRepairClicked()
    {
        OnRepairButtonClicked?.Invoke();
    }

    private void OnFlyEnergyChanged(int obj)
    {
        batteryText.text = $"{obj:000}%";
    }

    private void OnArmorChanged(int obj)
    {
        armorText.text = $"{obj:00}";
    }

    private void OnCoinAmountChanged(int coins)
    {
        coinsText.text = $"${coins:0000000}";
    }

    private void OnDisable()
    {
        startingButton.Play -= onPlayButton;
        startingButton.PayShip -= onPayShipButton;
        startingButton.Repair -= onRepairClicked;
        playRewardAdvButton.onClick.RemoveAllListeners();
        
        // _bank.CoinAmountChanged -= OnCoinAmountChanged;
        // _bank.ArmorChanged -= OnArmorChanged;
        // _bank.FlyEnergyChanged -= OnFlyEnergyChanged;
    }

    private void onPayShipButton()
    {
        OnPayShipButtonClicked?.Invoke();
    }

    private void onPlayButton()
    {
        OnPlayButtonClicked?.Invoke();
    }
    
    public void UpdateShipModel(string shipModel)
    {
        shipModelText.text = shipModel;
    }

    public void UpdateShipPrice(int shipPrice)
    {
        shipPriceText.text = shipPrice.ToString();
    }
    
    public void UpdateAvatars(CosmoShipData[] shipsData, ShipStateData[] shipStates)
    {
        if (shipAvatars.Count > 0)
        {
            foreach (var avatar in shipAvatars)
            {
                avatar.ShipSelected -= onButtonShipSelected;
                Destroy(avatar.gameObject);
            }
            
            shipAvatars.Clear();
        }
        
        var shipStatesDict = shipStates.ToDictionary(s => s.shipID);
        
        foreach (var item in shipsData)
        {
            var button = Instantiate(buttonPrefab, shipAvatarsContainer);

            shipStatesDict.TryGetValue(item.ShipId, out var state);

            bool isPaid = state?.isPaid ?? false;
            bool isFixed = state?.isFixed ?? false;
            
            button.Setup(item.ShipAvatar, item.ShipId, isPaid);
            button.ShipSelected += onButtonShipSelected;
            shipAvatars.Add(button);
        }
    }

    public void UpdateStartingButtonState(StartingButton.StartingButtonMode mode)
    {
        startingButton.SetActionKind(mode);
    }
    
    private void onButtonShipSelected(string obj)
    {
        OnShipSelectedButtonClicked?.Invoke(obj);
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
