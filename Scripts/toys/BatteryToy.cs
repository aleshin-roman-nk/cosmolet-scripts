using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatteryToy : ToyBase
{
    [SerializeField] private ParticleSystem _fx;
    public override void UpdateToy()
    {
        transform.Rotate(0, 120 * Time.deltaTime, 0);
    }

    public override void Affect(IPlayer p)
    {
        _soundManager.PlayEffect("battery");
        p.AddFlyEnergy(3);
        Instantiate(_fx, gameObject.transform.position, Quaternion.identity, null);
        Hide();
    }

    protected override void OnStart()
    {
        transform.Rotate(0, Random.Range(0, 180), 0);
    }
}
