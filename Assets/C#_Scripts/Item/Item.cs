using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Item
{
    public int ID { get; protected set; }
    public string Name { get; protected set; }
    public string Description { get; protected set; }
    public string FlavorText { get; protected set; }
    public int Price { get; protected set; }
    public int Quantity { get; protected set; }
    public string UISpriteName { get; protected set; } // Used for addressable sprites

    protected const float RESELL_RATE = 0.4f; // 40% resell rate

    #region Constructors
    public Item()
    {
        ID = -1;
        Name = "Default Item Name";
        Description = "No description.";
        FlavorText = "No flavor text.";
        Price = 0;
        Quantity = 1;
        UISpriteName = "No_Sprite_Available.png";
    }

    public Item(int id, string name, string description, int price)
    {
        ID = id;
        Name = name;
        Description = description;
        Price = price;
        Quantity = 1;
    }
    #endregion

    public virtual void Use()
    {
        Debug.Log("You used " + Name);
    }

    public int GetResellValue()
    {
        return (int)(Price * RESELL_RATE);
    }

    public void IncreaseQuantity(int amount)
    {
        Quantity = Mathf.Clamp(Quantity + amount, 0, 99);
    }
}