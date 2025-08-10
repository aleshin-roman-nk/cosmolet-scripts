using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AbilitiCoolDownPageElement : MonoBehaviour
{
    [SerializeField] private ShipAbilityStats _abilityStats;
    [SerializeField] private TextMeshProUGUI cdText;
    
    // Start is called before the first frame update
    void Start()
    {
        _abilityStats.CoolDownStateChanged += CoolDownStateChanged;
    }

    private void CoolDownStateChanged(AbilityPhase phase, float time)
    {
        switch (phase)
        {
            case AbilityPhase.Ready: cdText.text = "(R)"; break;
            case AbilityPhase.Active: cdText.text = $"a.{time:F1}"; break;
            case AbilityPhase.Cooldown: cdText.text = $"c{time:F1}"; break;
        }
        
    }
}
