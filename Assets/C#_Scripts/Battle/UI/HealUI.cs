using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class HealUI : MonoBehaviour
{
    public bool opened = false;
    public bool transitioning = false;
    const float openedHeight = 304.81f;
    const float closedHeight = 0;
    Vector2 offscreenPos;
    Vector2 onScreenPos;
    RectTransform rt;
    TurnManager tm;

    private Coroutine ExpandRoutine;
    private Coroutine CompressRoutine;

    public Ability healSingle { get; private set; }
    public Ability healTeam { get; private set; }
    protected Ability[] HealAbilities;

    // Start is called before the first frame update
    void Start()
    {
        tm = GameObject.FindGameObjectWithTag("TurnManager").GetComponent<TurnManager>();
        rt = GetComponent<RectTransform>();
        onScreenPos = new Vector2(0, -342.6f);
        offscreenPos = new Vector2(3000, -342.6f);
        rt.sizeDelta = new Vector2(rt.sizeDelta.x, closedHeight);
        rt.localPosition = offscreenPos;
        StartCoroutine(InitializeHealOptions());
    }

    // Update is called once per frame
    void Update()
    {
    }

    // Activated from button
    public void PickHeal(int index)
    {
        tm.CurrentPlayerActor.PickedHeal(GetHealAtIndex(index));
        Close();
    }

    public Ability GetHealAtIndex(int index)
    {
        Ability chosenHeal = null;
        if (index >= 0 && index < HealAbilities.Length)
            chosenHeal = HealAbilities[index];
        else
        {
            Debug.LogError("HealUI cannot return heal ability at index: " + index);
        }
        return chosenHeal;
    }

    public void Open()
    {
        if (transitioning)
        {
            if(ExpandRoutine != null)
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

    IEnumerator InitializeHealOptions()
    {
        string healName = "HealSingle"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(healName, transform); // Instantiate attack prefab
        healSingle = transform.Find(healName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab

        healName = "HealTeam"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(healName, transform); // Instantiate attack prefab
        healTeam = transform.Find(healName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab

        HealAbilities = new Ability[] { healSingle, healTeam };
    }
}
