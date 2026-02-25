using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopNPC : OverworldNPC
{
    private ShopUI shop;

    protected override void Start()
    {
        base.Start();
        shop = cm.shopUI;
    }

    protected override void Talk()
    {
        StartCoroutine(AILoop());
    }

    IEnumerator AILoop()
    {
        yield return Greet();                                   // Greet the player
        FillShop();                                             // Fill up shop with items
        shop.Open();                                            // Open shop
        yield return new WaitUntil(() => shop.IsOpen == true);  // Wait for shop to be open
        yield return new WaitUntil(() => shop.IsOpen == false); // Wait until player leaves shop
        ResetShop();                                            // Reset the shop
        yield return Goodbye();                                 // Farewell
        player.IsDead = false;                                  // Allow player to move
        isTalking = false;                                      // Allow NPC to be talked to again
    }

    IEnumerator Greet()
    {
        cm.dialogBox.NameTag.text = "FrogChamp";
        cm.dialogBox.Dialog.text = "";
        cm.dialogBox.LeftSprite.sprite = dialogSprite;
        yield return cm.SlideInDialogBox();
        yield return cm.FadeOpaque(cm.dialogBox.LeftSprite, 0.25f);
        yield return cm.RollText("Buy somethin' ya ribbitch.");
        yield return cm.FadeTransparent(cm.dialogBox.LeftSprite, 0.25f);
        yield return cm.SlideOutDialogBox();
    }

    void FillShop()
    {
        shop.FillBuyStock(); // Fill shop with items
        shop.FillSellStock(); // fill resell shop with player items
    }

    void ResetShop()
    {
        shop.ResetStock(); // Reset shop items
    }

    IEnumerator Goodbye()
    {
        cm.dialogBox.NameTag.text = "FrogChamp";
        cm.dialogBox.Dialog.text = "";
        yield return cm.SlideInDialogBox();
        yield return cm.FadeOpaque(cm.dialogBox.LeftSprite, 0.25f);
        yield return cm.RollText("Scram, ribbitch.");
        yield return cm.FadeTransparent(cm.dialogBox.LeftSprite, 0.25f);
        yield return cm.SlideOutDialogBox();
    }
}