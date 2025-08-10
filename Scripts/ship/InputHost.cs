using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputHost : MonoBehaviour
{
    public GameObject desktopInputSourceObj;
    public GameObject mobileInputSourceObj;

    [SerializeField] private bool forceDebugMobile = false;
    
    public IShipInputSource InputSource { get; private set; }

    private IEnumerator Start()
    {
        // Не используем Awake — все объекты уже инициализировались
        var detector = FindAnyObjectByType<PlatformDetector>();

        // Fallback: если не найден — сразу определяем по отладке
        if (detector == null)
        {
            Setup(forceDebugMobile);
            yield break;
        }

        // Ждём, пока PlatformDetector получит информацию
        while (!detector.IsReady)
        {
            yield return null;
        }

        bool isMobile = detector.IsMobilePlatformApp || forceDebugMobile;
        Setup(isMobile);
    }

    private void Setup(bool isMobile)
    {
        if (isMobile)
        {
            InputSource = mobileInputSourceObj.GetComponent<IShipInputSource>();
            mobileInputSourceObj.SetActive(true);
            desktopInputSourceObj.SetActive(false);
        }
        else
        {
            InputSource = desktopInputSourceObj.GetComponent<IShipInputSource>();
            mobileInputSourceObj.SetActive(false);
            desktopInputSourceObj.SetActive(true);
        }
    }
}
