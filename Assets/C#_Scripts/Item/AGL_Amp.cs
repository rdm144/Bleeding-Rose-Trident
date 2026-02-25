using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class AGL_Amp : Item
{
    public AGL_Amp()
    {
        ID = 3;
        Name = "AGL Amp";
        Description = "Doubles Agility stat for 2 turns.";
        Price = 100;
        Quantity = 1;
        UISpriteName = "AGL_Amp";
        FlavorText = "Forces the mind to experience time at a much slower rate, which " +
            "allows for extremely fast reaction times. Prolonged use causes an unending " +
            "deceleration of perceived time, and could lead to severe mental decay.";
    }

    // Cannot serialize Ability, so create one on item use
    public override void Use()
    {
        // Get target
        // Get user
        // Create Ability
    }
}