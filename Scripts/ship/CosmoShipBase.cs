using System;
using System.Collections;
using ship;
using UnityEngine;

public abstract class CosmoShipBase : MonoBehaviour, IShipAbilityTarget
{
    [SerializeField] private GameObject shipBody;
    [SerializeField] private GameObject explosionPrefab;
    
    private float maxForwardSpeed = 40;
    private float speedForward = 0;
    private float speedSide = 0;

    public Vector3 Velocity => _stopped ? Vector3.zero : new Vector3(speedSide, 0, speedForward * _slowDownFactor);
    public bool Stopped => _stopped;
    
    public int Armor { get; private set; }
    public event Action<ToyBase> OnMeetToy;
    public event Action OnDestroyed;
    public event Action<AbilityPhase, float> OnCoolDownStateChanged;

    private float _slowDownFactor = 1;
    
    private CosmoShipControlBase _cosmoShipControlBase;
    private IShipAbility _ability;
    
    private bool _stopped = false;
    
    private void Awake()
    {
        _cosmoShipControlBase = GetComponent<CosmoShipControlBase>();
        _cosmoShipControlBase.AbilitiHasRun += AbilityHasRun;
        
        _ability = GetComponent<IShipAbility>();

        if (_ability != null)
        {
            _ability.CoolDownChanged += AbilityOnCoolDownChanged;
            _ability.AttachTarget(this);            
        }
    }
    
    private void AbilityOnCoolDownChanged(AbilityPhase arg1, float arg2)
    {
        OnCoolDownStateChanged?.Invoke(arg1, arg2);
    }

    private void AbilityHasRun()
    {
        _ability?.Activate();
    }
    
    public void InitProperties(ShipStates data)
    {
        _cosmoShipControlBase.SetProperties(data);
        Armor = data.Armor;
        maxForwardSpeed = data.MaxForwardSpeed;
    }

    private bool _isOutOfControl = false;
    
    private void Update()
    {
        if (_stopped) return;
        //if (_isOutOfControl) return;
        
        // If speed is zero, the ship can not move anywhere.
        var speedFactor = Mathf.InverseLerp(0, maxForwardSpeed, speedForward);

        _cosmoShipControlBase.ProcessInput(_isOutOfControl);
        speedSide = _cosmoShipControlBase.CurrentLateralSpeed * speedFactor;
        //var yawRotation = Mathf.Atan2(speedX, speedForward) * Mathf.Rad2Deg;
        //transform.eulerAngles = new Vector3(0, yawRotation, -_cosmoShipSteering.CurrentTilt);
        transform.eulerAngles = new Vector3(0, 0, -_cosmoShipControlBase.CurrentTilt * speedFactor);
    }

    public void Stop()
    {
        _stopped = true;
    }
    
    public void Die()
    {
        StartCoroutine(dieCoroutine());
    }

    public void FlyEnergyOut()
    {
        _isOutOfControl = true;
        StartCoroutine(fallCoroutine());
    }
    
    public void Go()
    {
        shipBody.SetActive(true);
        StartCoroutine(go());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!shipBody.activeSelf) return;
        var o = other.GetComponent<ToyBase>();
        if (o != null)
        {
            OnMeetToy?.Invoke(o);
        }
    }

    private IEnumerator go()
    {
        _stopped = false;
        _isOutOfControl = false;
        _isDead = false;
        
        var animateFloat = new AnimateFloat
        {
            OnAnimationStep = (s) => { speedForward = s; }
        };

        yield return StartCoroutine(animateFloat.Animate(0, maxForwardSpeed, 1.5f));
    }

    private bool _isDead = false;
    
    private IEnumerator dieCoroutine()
    {
        _isDead = true;
        
        shipBody.SetActive(false);

        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        
        var animateFloat = new AnimateFloat
        {
            OnAnimationStep = (s) => { speedForward = s; }
        };

        yield return StartCoroutine(animateFloat.Animate(maxForwardSpeed, 0, 1.5f));

        OnDestroyed?.Invoke();
    }

    private IEnumerator fallCoroutine()
    {
        var fallSpeed = 0f;
        var gravity = 6;
        
        while (!_isDead)
        {
            fallSpeed += gravity * Time.deltaTime;

            Vector3 pos = transform.position;
            pos.y -= fallSpeed * Time.deltaTime;

            transform.position = pos;

            yield return null;
        }
    }
    
    public void ChangeSlowDown(float slowDownFactor)
    {
        //_slowDownFactor = slowDownFactor;
        Time.timeScale = slowDownFactor;
    }

    public void ResetSlowDown()
    {
        //_slowDownFactor = 1;
        Time.timeScale = 1;
    }
}