using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombToy :  ToyBase
{
	[SerializeField] private ParticleSystem _fx;
	[SerializeField] private int damage;

	public override void UpdateToy()
	{
		transform.Rotate(0, 50 * Time.deltaTime, 0);
	}

	public override void Affect(IPlayer p)
	{
		Instantiate(_fx, gameObject.transform.position, Quaternion.identity, null);
		p.CauseDamage(damage);
		Hide();
	}
}
