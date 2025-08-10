using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonLink : MonoBehaviour
{
    // Ссылка на Telegram канал
    [SerializeField] private string telegramUrl = "https://t.me/your_channel_name";

    void Start()
    {
        // Получаем компонент Button
        Button button = GetComponent<Button>();
        
        // Подписываемся на событие клика
        button.onClick.AddListener(OpenTelegramChannel);
    }

    void OpenTelegramChannel()
    {
        // Открываем Telegram канал в браузере или приложении
        Application.OpenURL(telegramUrl);
    }
}
