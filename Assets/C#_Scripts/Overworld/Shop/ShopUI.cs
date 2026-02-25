using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    public GameObject buyUI;
    public GameObject sellUI;
    public Text title;
    public Text description;
    public Text flavor;
    public Text price;
    public Text resell;
    public Text owned;
    public Text currency;
    public Button buyTab;
    public Button sellTab;
    public Button buyButton;
    public Button sellButton;
    public ShopItem shopItemPrefab;

    private bool transitioning;
    private const float LERP_SPEED = 15;
    private const float ACTIVATED_X = 0;
    private const float DEACTIVATED_X = -720;

    protected List<int> IDsToStock;
    public List<ShopItem> BuyStock;
    public List<ShopItem> SellStock;
    ShopItem currentItem;

    public bool IsOpen { get; private set; } // Allows NPCs to check the shop's current state.

    // Start is called before the first frame update
    void Start()
    {
        BuyStock = new List<ShopItem>();
        SellStock = new List<ShopItem>();
        IDsToStock = new List<int>() { 0, 2, 3, 4};
        transitioning = false;
        IsOpen = false;
        ActivateBuyTab(); // default to the buy tab
        ResetStock();
    }

    public void Open()
    {
        if (transitioning)
            StopAllCoroutines();
        StartCoroutine(SlideInUI());
    }

    public void Close()
    {
        if (transitioning)
            StopAllCoroutines();
        StartCoroutine(SlideOutUI());
    }

    public IEnumerator SlideInUI()
    {
        Vector2 Target = new Vector2(ACTIVATED_X, transform.localPosition.y);
        while (transform.localPosition.x < ACTIVATED_X - 0.5f)
        {
            transform.localPosition = Vector2.Lerp(transform.localPosition, Target, LERP_SPEED * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        transform.localPosition = Target;
        IsOpen = true;
    }

    public IEnumerator SlideOutUI()
    {
        Vector2 Target = new Vector2(DEACTIVATED_X, transform.localPosition.y);
        while (transform.localPosition.x > DEACTIVATED_X + 0.5f)
        {
            transform.localPosition = Vector2.Lerp(transform.localPosition, Target, LERP_SPEED * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        transform.localPosition = Target;
        IsOpen = false;
        ActivateBuyTab(); // reset to buy tab
    }

    public void ActivateBuyTab()
    {
        ResetUI();
        buyTab.interactable = false;
        sellTab.interactable = true;
        buyUI.transform.localPosition = new Vector3(0, 0, 0);
        sellUI.transform.localPosition = new Vector3(DEACTIVATED_X, 0, 0);
    }

    public void ActivateSellTab()
    {
        ResetUI();
        foreach (ShopItem item in SellStock)
            Destroy(item.gameObject);
        SellStock.Clear();
        FillSellStock();
        buyTab.interactable = true;
        sellTab.interactable = false;
        buyUI.transform.localPosition = new Vector3(DEACTIVATED_X, 0, 0);
        sellUI.transform.localPosition = new Vector3(0, 0, 0);
    }

    public void ResetStock()
    {
        ResetUI();

        foreach (ShopItem item in BuyStock)
            Destroy(item.gameObject);
        BuyStock.Clear();

        foreach (ShopItem item in SellStock)
            Destroy(item.gameObject);
        SellStock.Clear();

        SaveDataManager.Load(SaveType.Player);
        currency.text = "Sparks: " + SaveDataManager.playerdata.inventory.Sparks.ToString();
    }

    void ResetUI()
    {
        currentItem = null;
        buyButton.interactable = false;
        sellButton.interactable = false;
        title.text = "Select an item";
        description.text = "Tap an item to see its description.";
        flavor.text = "";
        price.text = "Price: -- Sparks";
        owned.text = "Owned: --";
        resell.text = "Resell: -- Sparks";
        SetCurrencyText();
    }

    public virtual void FillBuyStock()
    {
        ItemList table = new ItemList();
        Transform content = transform.Find("BuyUI/Scroll View/Viewport/Content");

        foreach(int id in IDsToStock)
        {
            GameObject newObject = Instantiate(shopItemPrefab.gameObject, content); // create a ShopItem
            ShopItem shopItemInstance = newObject.GetComponent<ShopItem>();
            BuyStock.Add(shopItemInstance); // Add item to stock
            shopItemInstance.SetItem(table.SearchItemID(id));
            shopItemInstance.SetIcon();
            newObject.GetComponent<Button>().onClick.AddListener(delegate { SelectItem(shopItemInstance); });
        }
    }

    public virtual void FillSellStock()
    {
        Transform content = transform.Find("SellUI/Scroll View/Viewport/Content");

        SaveDataManager.Load(SaveType.Player);
        foreach (Item i in SaveDataManager.playerdata.inventory.itemsList)
        {
            GameObject newObject = Instantiate(shopItemPrefab.gameObject, content); // create a ShopItem
            ShopItem shopItemInstance = newObject.GetComponent<ShopItem>();
            SellStock.Add(shopItemInstance); // Add item to stock
            shopItemInstance.SetItem(i);
            shopItemInstance.SetIcon();
            newObject.GetComponent<Button>().onClick.AddListener(delegate { SelectItem(shopItemInstance); });
        }
    }

    public void BuyItem()
    {
        if (currentItem != null) // check if current item is not null
        {
            //Debug.Log("Buying item: " + currentItem.myItem.Name);
            SaveDataManager.Load(SaveType.Player); // load file
            if(SaveDataManager.playerdata.inventory.Sparks >= currentItem.myItem.Price) // Check if player can afford the item
            {
                bool foundCopy = false; // Check if inventory already has the item
                foreach(Item i in SaveDataManager.playerdata.inventory.itemsList) // worst case time complexity is O(n)
                {
                    if(i.ID == currentItem.myItem.ID) // If so, increase the item's quantity
                    {
                        //Debug.Log("Found item in save file");
                        foundCopy = true;
                        i.IncreaseQuantity(1);
                        break;
                    }
                }
                if(foundCopy == false) // If not, add the item to the list
                {
                    //Debug.Log("Did not find item in save file. Adding it to the list.");
                    SaveDataManager.playerdata.inventory.itemsList.Add(currentItem.myItem);
                }
                SaveDataManager.playerdata.inventory.AddSparks(-1 * currentItem.myItem.Price); // decrease the player's currency by the price
                SaveDataManager.Save(SaveType.Player); // save file

                currentItem.SetOwnedText(owned); // Update shop UI
                SetCurrencyText();
                /*Debug.Log("Player now owns " + SaveDataManager.playerdata.inventory.itemsList.Find(i => i.ID == currentItem.myItem.ID).Quantity);
                Debug.Log("Player currency is now " + SaveDataManager.playerdata.inventory.Sparks.ToString());
                Debug.Log("Current inventory " + SaveDataManager.playerdata.inventory.ToString());*/
            }
            else
            {
                Debug.Log("Cannot afford item. Price: " + currentItem.myItem.Price + ", current amount: " +
                    SaveDataManager.playerdata.inventory.Sparks);
            }
        }
        else
        {
            Debug.LogError("Cannot buy item. The item is null.");
        }
    }

    public void SellItem()
    {
        if (currentItem != null) // check if current item is not null
        {
            //Debug.Log("Buying item: " + currentItem.myItem.Name);
            SaveDataManager.Load(SaveType.Player); // load file
            bool foundItem = false; // Check if inventory already has the item
            foreach (Item i in SaveDataManager.playerdata.inventory.itemsList) // worst case time complexity is O(n)
            {
                if (i.ID == currentItem.myItem.ID) // If so, reduce quantity by 1
                {
                    //Debug.Log("Found item in save file");
                    foundItem = true;
                    i.IncreaseQuantity(-1); // Reduce quantity
                    SaveDataManager.playerdata.inventory.AddSparks(currentItem.myItem.GetResellValue()); // increase the player's currency by the resell value
                    if (i.Quantity <= 0) // remove item if the quantity is less than 1
                    {
                        SaveDataManager.playerdata.inventory.itemsList.Remove(i); // Remove item from saved inventory
                        SaveDataManager.Save(SaveType.Player); // Must save the file BEFORE removing UI elements
                        SellStock.Remove(currentItem); // Remove selected item from the list
                        Destroy(currentItem.gameObject); // Destroy the instanced ShopItem prefab
                        currentItem = null;
                        ResetUI();
                    }
                    else
                        SaveDataManager.Save(SaveType.Player); // Must save the file BEFORE updating the UI
                    SetCurrencyText(); // Update the currency UI
                    if(currentItem != null) currentItem.SetOwnedText(owned); // Update shop UI
                    break;
                }
            }
            if (foundItem == false) // If not, throw an error
                Debug.LogError("Cannot sell item. The item was not found in the player's inventory.");

            /*foreach (Item i in SaveDataManager.playerdata.inventory.itemsList)
                Debug.Log("Inventory contains: " + i.Name);*/
        }
        else
            Debug.LogError("Cannot sell item. The item is null.");
    }

    // Activated by clicking on shop items
    public void SelectItem(ShopItem selectedItem)
    {
        //Debug.Log("Selected " + selectedItem.myItem.Name);
        currentItem = selectedItem;
        if (buyTab.interactable == false)
        {
            buyButton.interactable = true;
            selectedItem.SetPriceText(price);
        }
        else if (sellTab.interactable == false)
        {
            sellButton.interactable = true;
            selectedItem.SetResellText(resell);
        }
            
        selectedItem.SetTitle(title);
        selectedItem.SetDescriptionText(description);
        selectedItem.SetFlavorText(flavor);
        selectedItem.SetOwnedText(owned);
        //SetCurrencyText();
    }

    public void SetCurrencyText()
    {
        SaveDataManager.Load(SaveType.Player);
        currency.text = "Sparks: " + SaveDataManager.playerdata.inventory.Sparks.ToString();
    }
}