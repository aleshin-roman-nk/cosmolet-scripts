using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundToy : ToyBase
{
    public override void UpdateToy()
    {
    }

    public override void Affect(IPlayer p)
    {
        p.Fatal();
    }
}
