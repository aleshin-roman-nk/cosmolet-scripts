using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class PlatformDetector : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI platformText;
    
    public bool IsMobilePlatformApp { get; private set; }
    public bool IsReady { get; private set; } = false;
    
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void IsMobilePlatform();
#endif

    private void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        IsMobilePlatform();
#else
        OnMobileCheckResult("false"); // fallback для редактора
#endif
    }

    // Метод вызывается из JS
    // public void OnMobileCheckResult(string isMobile)
    // {
    //     //bool mobile = isMobile == "true";
    //     //Debug.Log("Is mobile platform: " + mobile);
    //
    //     IsMobilePlatformApp = isMobile == "true";;
    //     
    //     if (IsMobilePlatformApp)
    //     {
    //         // Включи touch-управление
    //         platformText.text = "Mobile platform";
    //     }
    //     else
    //     {
    //         // Включи управление с клавиатуры
    //         platformText.text = "Desktop platform";
    //     }
    // }
    
    public void OnMobileCheckResult(string isMobile)
    {
        IsMobilePlatformApp = isMobile == "true";
        IsReady = true;

        platformText.text = IsMobilePlatformApp ? "Mobile platform" : "Desktop platform";
    }
}
