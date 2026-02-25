using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class Vaccine : Item
{
    public Vaccine()
    {
        ID = 7;
        Name = "Vaccine";
        Description = "Cures Virus.";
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