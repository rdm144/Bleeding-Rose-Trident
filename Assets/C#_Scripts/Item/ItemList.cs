using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemList
{
    Dictionary<int, Item> List;
    public ItemList()
    {
        List = new Dictionary<int, Item>();
        InitializeList();
    }

    void InitializeList()
    {
        List.Add(0, new Digital_Rose());
        List.Add(1, new Item(1, "Resurrection", "Revive KO'd party member to full health.", 500000));
        List.Add(2, new PWR_Amp());
        List.Add(3, new AGL_Amp());
        List.Add(4, new END_Amp());
        List.Add(5, new Item(5, "HP Amp", "Doubles user's Max Health during battle.", 100));
        List.Add(6, new Item(6, "BLD Amp", "Doubles user's Blood Rate during battle.", 100));
        List.Add(7, new Vaccine()); // - hp per turn
        List.Add(8, new Item(8, "Tourniquet", "Cures Bleed.", 100)); // - bld per turn
        List.Add(9, new Item(9, "Neuroleptic", "Cures Fear.", 100)); // skip turns
        List.Add(10, new Soul_Mirror()); // become enemy
        List.Add(11, new Item(11, "Dephasing Channel", "Cures Entanglement.", 100)); // copy dmg
        List.Add(12, new Item(12, "Overflow", "Doubles user's Max Blood during battle.", 100));
        // Add more items to the list here
    }

    public int GetListSize()
    {
        return List.Count;
    }

    public Item SearchItemID(int id)
    {
        if (List.TryGetValue(id, out Item foundItem))
            return foundItem;
        else
        {
            Debug.LogError("ItemList could not find item of id " + id);
            return new Item();
        }
    }
}
