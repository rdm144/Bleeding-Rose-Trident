using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum AttackButtonType { Skill1, Skill2, Skill3, Skill4}

public class AttackUI : MonoBehaviour
{
    bool opened = false;
    bool transitioning = false;
    const float EXPANDED_SIZE_DELTA_Y = 560;
    const float CLOSED_SIZE_DELTA_Y = 0;
    const float LERP_SPEED = 15;
    float[] localX = new float[] { 0, 419.5f, 0 };
    Vector2 offscreenPos;
    Vector2 onScreenPos;
    RectTransform rt;

    public GameObject Skill1Button { get; private set; }
    public GameObject Skill2Button { get; private set; }
    public GameObject Skill3Button { get; private set; }
    public GameObject Skill4Button { get; private set; }

    // Start is called before the first frame update
    void Start()
    {
        rt = GetComponent<RectTransform>();
        onScreenPos = new Vector2(rt.localPosition.x, -62); // x position varies between 1st and 2nd players
        offscreenPos = new Vector2(3000, -62);
        rt.localPosition = offscreenPos;
        GetButtons();
    }

    void GetButtons()
    {
        string contentPath = "Viewport/Content/";
        Skill1Button = transform.Find(contentPath + "Skill 1").gameObject;
        Skill2Button = transform.Find(contentPath + "Skill 2").gameObject;
        Skill3Button = transform.Find(contentPath + "Skill 3").gameObject;
        Skill4Button = transform.Find(contentPath + "Skill 4").gameObject;
    }

    /// <summary>
    /// Applies info to a specific Attack UI button.
    /// </summary>
    /// <param name="buttonType">The general name of the button. Must be Attack, Skill 1, Skill 2, or Super.</param>
    /// <param name="name">The name of the specific Ability.</param>
    /// <param name="cost">The cost of the Ability.</param>
    public void SetButtonInfo(AttackButtonType buttonType, string name, int cost)
    {
        GameObject button = Skill1Button;

        switch(buttonType)
        {
            case AttackButtonType.Skill1: button = Skill1Button; break;
            case AttackButtonType.Skill2: button = Skill2Button; break;
            case AttackButtonType.Skill3: button = Skill3Button; break;
            case AttackButtonType.Skill4: button = Skill4Button; break;
            default: Debug.Log("Attack UI cannot find button named: " + buttonType + ". Perhaps it was misspelled/not using capitals?"); break;
        }

        button.transform.Find("Name").GetComponent<Text>().text = name;
        button.transform.Find("Cost").GetComponent<Text>().text = cost.ToString() + " % BP";
    }

    public void Open()
    {
        if (transitioning)
            StopAllCoroutines();
        rt.localPosition = onScreenPos;
        StartCoroutine(Expand());
    }

    public void Close()
    {
        if (transitioning)
            StopAllCoroutines();
        StartCoroutine(Compress());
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
        Vector2 target = new Vector2(rt.sizeDelta.x, EXPANDED_SIZE_DELTA_Y);
        while (rt.sizeDelta.y < EXPANDED_SIZE_DELTA_Y - 0.5f)
        {
            rt.sizeDelta = Vector2.Lerp(rt.sizeDelta, target, LERP_SPEED * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        rt.sizeDelta = target;
        opened = true;
        transitioning = false;
    }

    public IEnumerator Compress()
    {
        transitioning = true;
        Vector2 target = new Vector2(rt.sizeDelta.x, CLOSED_SIZE_DELTA_Y);
        while (rt.sizeDelta.y > CLOSED_SIZE_DELTA_Y + 0.5f)
        {
            rt.sizeDelta = Vector2.Lerp(rt.sizeDelta, target, LERP_SPEED * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        rt.sizeDelta = target;
        rt.localPosition = offscreenPos;
        opened = false;
        transitioning = false;
    }
}