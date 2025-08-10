using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPlayer
{
	void AddCoin(int coins);
	void CauseDamage(int  damage);
	void Fatal();
	void AddFlyEnergy(int fe);
}
