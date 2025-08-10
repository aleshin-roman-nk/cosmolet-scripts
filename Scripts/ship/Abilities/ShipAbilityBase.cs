using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ShipAbilityBase : MonoBehaviour, IShipAbility
{
    [SerializeField] private int CoolDownDuration = 5;
    [SerializeField] private float AbilityDuration = 2.5f;
    
    public event Action<AbilityPhase, float> CoolDownChanged;
    
    private bool _abilityWorks = false;
    protected IShipAbilityTarget Target;
    
    protected abstract void StartAbility();
    protected abstract void FinishAbility();
    
    private void Start()
    {
        CoolDownChanged?.Invoke(AbilityPhase.Ready, 0);
    }
    
    private IEnumerator _runAbilityCoroutine()
    {
        float updateInterval = 0.5f;
        float lastUpdateTime;
        float realStartTime;

        _abilityWorks = true;

        // Применяем эффект абилки
        StartAbility();

        // --- Фаза действия абилки ---
        float slowDownTime = AbilityDuration;
        realStartTime = Time.realtimeSinceStartup;
        lastUpdateTime = realStartTime;
        CoolDownChanged?.Invoke(AbilityPhase.Active, slowDownTime);

        while (slowDownTime > 0f)
        {
            yield return null;

            float now = Time.realtimeSinceStartup;
            float delta = now - lastUpdateTime;
            slowDownTime -= delta;

            if (now - realStartTime >= updateInterval)
            {
                CoolDownChanged?.Invoke(AbilityPhase.Active, Mathf.Max(slowDownTime, 0f));
                realStartTime = now;
            }

            lastUpdateTime = now;
        }

        // Эффект закончился — возвращаем исходное значение
        FinishAbility();

        // --- Фаза отката ---
        float cooldownTime = CoolDownDuration;
        realStartTime = Time.realtimeSinceStartup;
        lastUpdateTime = realStartTime;
        CoolDownChanged?.Invoke(AbilityPhase.Cooldown, cooldownTime);

        while (cooldownTime > 0f)
        {
            yield return null;

            float now = Time.realtimeSinceStartup;
            float delta = now - lastUpdateTime;
            cooldownTime -= delta;

            if (now - realStartTime >= updateInterval)
            {
                CoolDownChanged?.Invoke(AbilityPhase.Cooldown, Mathf.Max(cooldownTime, 0f));
                realStartTime = now;
            }

            lastUpdateTime = now;
        }

        // Всё завершено
        CoolDownChanged?.Invoke(AbilityPhase.Ready, 0f);
        _abilityWorks = false;
    }

    public void Activate()
    {
        if (_abilityWorks) return;
        StartCoroutine(_runAbilityCoroutine());
    }

    public void AttachTarget(IShipAbilityTarget target)
    {
        Target = target;
    }


}
