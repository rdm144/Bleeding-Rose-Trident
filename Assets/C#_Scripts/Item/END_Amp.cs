using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class END_Amp : Item
{
    public END_Amp()
    {
        ID = 4;
        Name = "END Amp";
        Description = "Doubles Endurance stat for 2 turns.";
        Price = 100;
        Quantity = 1;
        UISpriteName = "END_Amp";
        FlavorText = "Dampens the effects of all contact forces by artificially" +
            " increasing the body's inertia. Overuse may lead to inhibition of momement, " +
            "as the inertial forces would greatly outweigh the body's strength.";
    }

    // Cannot serialize Ability, so create one on item use
    public override void Use()
    {
        // Get target
        // Get user
        // Create Ability
    }
}