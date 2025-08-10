using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartingButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buttonText;
    
    public Action Play;
    public Action PayShip;
    public Action Repair;
    
    private void Start()
    {
        var button = GetComponent<Button>();
        button.onClick.AddListener(onClickMe);
    }

    private void onClickMe()
    {
        if(_startingButtonMode == StartingButtonMode.canPlay)
            Play?.Invoke();
        else if (_startingButtonMode == StartingButtonMode.canPay)
            PayShip?.Invoke();
        else if(_startingButtonMode == StartingButtonMode.fixingRequired)
            Repair?.Invoke();
    }

    public void SetActionKind(StartingButtonMode mode)
    {
        var image = GetComponent<Image>(); // Получаем компонент один раз
        _startingButtonMode = mode; // Устанавливаем режим сразу

        switch (mode)
        {
            case StartingButtonMode.canPlay:
                buttonText.text = "START";
                image.color = Color.white;
                break;

            case StartingButtonMode.canPay:
                buttonText.text = "PAY";
                image.color = Color.green;
                break;

            case StartingButtonMode.noMoney:
                buttonText.text = "NO MONEY";
                image.color = Color.red;
                break;
            
            case StartingButtonMode.fixingRequired:
                buttonText.text = "REPAIR";
                image.color = Color.yellow;
                break;
            
            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
        }
    }
    
    private StartingButtonMode _startingButtonMode;
    
    public enum StartingButtonMode
    {
        canPlay, canPay, noMoney, fixingRequired
    }
}
