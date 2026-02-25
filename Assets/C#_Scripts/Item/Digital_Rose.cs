using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class Digital_Rose : Item
{
    public Digital_Rose()
    {
        ID = 0;
        Name = "Digital Rose";
        Description = "This item is useless.";
        Price = 15;
        Quantity = 1;
        UISpriteName = "Digital_Rose";
        FlavorText = "A solo-developed two year project that ended as a complete waste of time. " +
            "This game is an extremely difficult 2D platformer with poor writing, unfair level design, " +
            "ugly animations, and terrible music. Do not buy this. Ever.";
    }

    // Cannot serialize Ability, so create one on item use
    public override void Use()
    {
        // Get target
        // Get user
        // Create Ability
    }
}
