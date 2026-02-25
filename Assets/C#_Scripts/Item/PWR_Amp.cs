using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class PWR_Amp : Item
{
    public PWR_Amp()
    {
        ID = 2;
        Name = "PWR Amp";
        Description = "Doubles Power stat for 2 turns.";
        Price = 100;
        Quantity = 1;
        UISpriteName = "PWR_Amp";
        FlavorText = "This Amplifier forces the body into a state of hyper-exertion, " +
            "pushing it to its limits. Since prolonged use is often fatal, the Amplifier " +
            "is set to dispell the target after some time.";
    }

    // Cannot serialize Ability, so create one on item use
    public override void Use()
    {
        // Get target
        // Get user
        // Create Ability
    }
}