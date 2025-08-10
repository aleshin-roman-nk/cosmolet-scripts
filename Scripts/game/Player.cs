using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class Player : MonoBehaviour, IPlayer
{
    [SerializeField] private PlayerSessionStats playerSessionStats;
    [SerializeField] private ShipAbilityStats shipAbilityStats;
    [SerializeField] private Transform shipBasePoint;
    [SerializeField] private Transform shieldBasePoint;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private GameObject shieldEffect;
    [SerializeField] private int energyLossPerDistancePer100m = 3;
    [SerializeField] private bool isImmortal = false;
    
    public Vector3 Velocity => _activeShip != null
        ? _activeShip.Velocity
        : Vector3.zero;

    public event Action ShipDestoyed;

    private bool Stopped => _activeShip == null || _activeShip.Stopped;

    private CosmoShipBase _activeShip = null;
    
    public Transform ActiveShipTransform => _activeShip ? _activeShip.transform : null;
    
    private SoundManager _soundManager = null;
    
    private float metersPerEnergy;
    private float _distanceSinceLastEnergyLoss = 0f;
    private bool _activeShipIsFalling = false;
    
    private void Update()
    {
        if(Stopped) return;
        
        float distanceDelta = Time.deltaTime * Velocity.z;
        playerSessionStats.AddDistance(distanceDelta);
        _distanceSinceLastEnergyLoss += distanceDelta;
        
        if(playerSessionStats.FlyEnergy > 0)
            while (_distanceSinceLastEnergyLoss >= metersPerEnergy)
            {
                if (playerSessionStats.FlyEnergy <= 0f) break;
                
                _distanceSinceLastEnergyLoss -= metersPerEnergy;

                playerSessionStats.ReduceFlyEnergy(1);
            }

        if (playerSessionStats.FlyEnergy <= 0 && !_activeShipIsFalling)
        {
            _activeShip.FlyEnergyOut();
            _activeShipIsFalling = true;
        }
    }

    public async Task PutShip(ShipPlayDataDto shipDataDto)
    {
        _soundManager ??= FindFirstObjectByType<SoundManager>();
        
        metersPerEnergy = 100f / energyLossPerDistancePer100m;
        _activeShipIsFalling = false;
        
        if (_activeShip != null)
        {
            _activeShip.OnMeetToy -= ShipOnMeetToy;
            _activeShip.OnDestroyed -= ActiveShipDestroyed;
            _activeShip.OnCoolDownStateChanged -= AbilityCoolDownStateChanged;

            Addressables.ReleaseInstance(_activeShip.gameObject);
        }
        
        var go = await shipDataDto.cosmoShipAssetReference.InstantiateAsync(shipBasePoint).Task;
        
        _activeShip = go.GetComponent<CosmoShipBase>();

        _activeShip.OnMeetToy += ShipOnMeetToy;
        _activeShip.OnDestroyed += ActiveShipDestroyed;
        _activeShip.OnCoolDownStateChanged += AbilityCoolDownStateChanged;
        
        _activeShip.InitProperties(shipDataDto.shipState);
        
        playerSessionStats.SetArmor(shipDataDto.armor);
        playerSessionStats.SetBattery(shipDataDto.flyingEnergy);
        
        _readyToGo = true;
    }

    private bool _readyToGo = false;
    public void Go()
    {
        if(!_readyToGo) return;
        _soundManager.PlayAmbient("game-music");
        _activeShip.Go();
    }
    
    private void AbilityCoolDownStateChanged(AbilityPhase phase, float time)
    {
        shipAbilityStats.SetAbilityState(phase, time);
    }

    public void StopShip()
    {
        _activeShip.Stop();
        _soundManager ??= FindFirstObjectByType<SoundManager>();
        _soundManager.StopAmbient();
        _readyToGo = false;
    }

    private void ActiveShipDestroyed()
    {
        StartCoroutine(destroyRoutine());
    }

    private IEnumerator destroyRoutine()
    {
        yield return new WaitForSeconds(2f);
        ShipDestoyed?.Invoke();
    }

    private void ShipOnMeetToy(ToyBase obj)
    {
        obj?.Affect(this);
    }

    public void AddCoin(int coins)
    {
        playerSessionStats.AddMoney(coins);
    }

    public void CauseDamage(int damage)
    {
        if(isImmortal) return;
        
        if (playerSessionStats.Armor <= 0)
        {
            Fatal();
            return;
        }
        
        playerSessionStats.ReduceArmor(damage);

        _soundManager.PlayEffect("ship-hit");
        PlayEffect();
    }

    public void Fatal()
    {
        if(isImmortal) return;
        
        playerSessionStats.SetArmor(0);
        _soundManager.PlayEffect("bang");
        _activeShip.Die();
    }

    public void AddFlyEnergy(int fe)
    {
        playerSessionStats.AddFlyEnergy(fe);
    }

    [ContextMenu("Play Effect")]
    private void PlayEffect()
    {
        Instantiate(shieldEffect, shieldBasePoint.transform.position, shieldBasePoint.transform.rotation);
        cameraShake.TriggerShake();
    }
}