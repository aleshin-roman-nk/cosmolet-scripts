using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ToyBase : MonoBehaviour
{
    [SerializeField] private ToyType toyType;
    [SerializeField] private float rate;
    public ToyType ToyT => toyType;
    public float Rate => rate;
    
    public abstract void UpdateToy();
    
    public abstract void Affect(IPlayer p);

    public bool IsFlying = false;

    protected SoundManager _soundManager = null;

    protected void Hide()
    {
        gameObject.SetActive(false);
    }

    public void RestoreThis()
    {
        gameObject.SetActive(true);
    }
    
    private void Start()
    {
        _soundManager ??= FindFirstObjectByType<SoundManager>();
        OnStart();
    }
    
    protected virtual void OnStart()
    {
        
    }
    
    public enum ToyType{ Bonus, Hazard, Obstacle }
}
