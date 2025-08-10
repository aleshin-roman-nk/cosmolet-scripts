using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class RepaitButton : MonoBehaviour
{
    private void Start()
    {
        var button = GetComponent<Button>();
        button.onClick.AddListener(onClickMe);
    }

    private void onClickMe()
    {
        _ = click();
    }

    private async Task click()
    {
        Debug.Log("click start");
        await Task.Delay(5000);
        Debug.Log("click end");
    }
}
