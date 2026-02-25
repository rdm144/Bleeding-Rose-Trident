using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class ShopItem : MonoBehaviour
{
    public Item myItem { get; protected set; }
    public Image icon;

    protected const float IMAGE_SCALE = 147;

    private void Start()
    {
        icon.rectTransform.localScale = new Vector3(IMAGE_SCALE, IMAGE_SCALE, 1); // Icon settings
        icon.raycastTarget = false;
        icon.color = Color.white;
        icon.type = Image.Type.Simple;
        icon.preserveAspect = true;
    }

    public void SetItem(Item newItem)
    {
        myItem = newItem;
    }

    public void SetTitle(Text title)
    {
        if (myItem != null)
            title.text = myItem.Name;
        else
            Debug.LogError("Cannot set ShopItem title! The associated Item is null!");
    }

    public void SetIcon()
    {
        if (myItem != null)
            StartCoroutine(GetAddressableSprite());
        else
            Debug.LogError("Cannot set ShopItem icon! The associated Item is null!");
    }

    public void SetDescriptionText(Text description)
    {
        if (myItem != null)
            description.text = myItem.Description;
        else
            Debug.LogError("Cannot set ShopItem description! The associated Item is null!");
    }
    
    public void SetFlavorText(Text flavor)
    {
        if (myItem != null)
            flavor.text = myItem.FlavorText;
        else
            Debug.LogError("Cannot set ShopItem flavor text! The associated Item is null!");
    }

    public void SetPriceText(Text price)
    {
        if (myItem != null)
        {
            if (myItem.Price == 1)
                price.text = "Price: " + myItem.Price.ToString() + " Spark";
            else
                price.text = "Price: " + myItem.Price.ToString() + " Sparks";
        }
        else
            Debug.LogError("Cannot set ShopItem price! The associated Item is null!");
    }

    public void SetOwnedText(Text owned)
    {
        if (myItem != null)
        {
            SaveDataManager.Load(SaveType.Player);
            List<Item> playerItemList = SaveDataManager.playerdata.inventory.itemsList;

            bool foundCopy = false; // Check if inventory already has the item
            foreach (Item i in playerItemList) // worst case time complexity is O(n)
            {
                if (i.ID == myItem.ID) // If so, increase the item's quantity
                {
                    foundCopy = true;
                    owned.text = "Owned: " + i.Quantity.ToString();
                    break;
                }
            }
            if (foundCopy == false) // If not, add the item to the list
                owned.text = "Owned: 0";
        }
        else
            Debug.LogError("Cannot set ShopItem owned amount! The associated Item is null!");
    }

    public void SetResellText(Text resell)
    {
        if (myItem != null)
        {
            if (myItem.Price == 1)
                resell.text = "Resell: " + myItem.GetResellValue().ToString() + " Spark";
            else
                resell.text = "Resell: " + myItem.GetResellValue().ToString() + " Sparks";
        }
        else
            Debug.LogError("Cannot set ShopItem resell value! The associated Item is null!");
    }

    IEnumerator GetAddressableSprite()
    {
        // Begin async loading, and store in a callback
        AsyncOperationHandle<Sprite> handle = Addressables.LoadAssetAsync<Sprite>(myItem.UISpriteName);

        // Wait for the sprite to either load, or fail loading
        while (handle.Status == AsyncOperationStatus.None)
            yield return null;

        // Set sprite if success; do nothing if failed.
        if(handle.Status == AsyncOperationStatus.Succeeded)
        {
            //Debug.Log("Loaded sprite icon: " + myItem.UISpriteName + " for item: " + myItem.Name);
            icon.sprite = handle.Result;
        }
        else
        {
            Debug.Log("Could not load sprite icon: " + myItem.UISpriteName + " for item: " + myItem.Name);
        }
    }
}