using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ShipAvatar : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image coveringImage;
    [SerializeField] private Color colorPaid;
    [SerializeField] private Color colorNotPaid;
    
    private string _shpiID;

    public event Action<string> ShipSelected;
    
    public void Setup(Sprite avatar, string shipID, bool isPaid)
    {
        var image = GetComponent<Image>();
        image.sprite = avatar;
        _shpiID = shipID;
        
        coveringImage.color = isPaid ? colorPaid : colorNotPaid;
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        ShipSelected?.Invoke(_shpiID);
    }
}