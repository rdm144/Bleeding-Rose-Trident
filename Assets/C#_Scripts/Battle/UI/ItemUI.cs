using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    public ShopItem shopItemPrefab;
    public List<ShopItem> ItemInventory;

    public bool opened = false;
    public bool transitioning = false;
    const float openedHeight = 304.81f;
    const float closedHeight = 0;
    Vector2 offscreenPos;
    Vector2 onScreenPos;
    RectTransform rt;
    
    private Coroutine ExpandRoutine;
    private Coroutine CompressRoutine;

    // Start is called before the first frame update
    void Start()
    {
        rt = GetComponent<RectTransform>();
        onScreenPos = new Vector2(0, -342.6f);
        offscreenPos = new Vector2(3000, -342.6f);
        rt.sizeDelta = new Vector2(rt.sizeDelta.x, closedHeight);
        rt.localPosition = offscreenPos;
        FillItemList();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void Open()
    {
        if (transitioning)
        {
            if (ExpandRoutine != null)
                StopCoroutine(ExpandRoutine);
            if (CompressRoutine != null)
                StopCoroutine(CompressRoutine);
        }
        rt.localPosition = onScreenPos;
        ExpandRoutine = StartCoroutine(Expand());
    }

    public void Close()
    {
        if (transitioning)
        {
            if (ExpandRoutine != null)
                StopCoroutine(ExpandRoutine);
            if (CompressRoutine != null)
                StopCoroutine(CompressRoutine);
        }
        CompressRoutine = StartCoroutine(Compress());
    }

    public void Toggle()
    {
        if (opened)
            Close();
        else
            Open();
    }

    public IEnumerator Expand()
    {
        transitioning = true;
        Vector2 target = new Vector2(rt.sizeDelta.x, openedHeight);
        float lerpspeed = 15;
        while (rt.sizeDelta.y < openedHeight - 0.5f)
        {
            rt.sizeDelta = Vector2.Lerp(rt.sizeDelta, target, lerpspeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        rt.sizeDelta = target;
        opened = true;
        transitioning = false;
    }

    public IEnumerator Compress()
    {
        transitioning = true;
        Vector2 target = new Vector2(rt.sizeDelta.x, closedHeight);
        float lerpspeed = 15;
        while (rt.sizeDelta.y > 0.5f)
        {
            rt.sizeDelta = Vector2.Lerp(rt.sizeDelta, target, lerpspeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        rt.sizeDelta = target;
        rt.localPosition = offscreenPos;
        opened = false;
        transitioning = false;
    }

    public void FillItemList()
    {
        Transform contentPath = transform.Find("Viewport/Content");

        SaveDataManager.Load(SaveType.Player);
        foreach (Item i in SaveDataManager.playerdata.inventory.itemsList)
        {
            GameObject newObject = Instantiate(shopItemPrefab.gameObject, contentPath); // create a ShopItem
            ShopItem shopItemInstance = newObject.GetComponent<ShopItem>();
            ItemInventory.Add(shopItemInstance); // Add item to stock
            shopItemInstance.SetItem(i);
            shopItemInstance.SetIcon();
            //newObject.GetComponent<Button>().onClick.AddListener(delegate { SelectItem(shopItemInstance); });
        }
    }
}
