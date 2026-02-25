using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class Soul_Mirror : Item
{
    public Soul_Mirror()
    {
        ID = 10;
        Name = "Soul Mirror";
        Description = "Cures Charm.";
        Price = 100;
        Quantity = 1;
    }

    // Cannot serialize Ability, so create one on item use
    public override void Use()
    {
        // Get target
        // Get user
        // Create Ability
    }
}