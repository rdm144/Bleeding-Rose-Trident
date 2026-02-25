using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DescriptionUI : MonoBehaviour
{
#pragma warning disable 0649
    [SerializeField] public Image image;
    [SerializeField] public Text description;
#pragma warning restore 0649

    TurnManager tm;

    // Start is called before the first frame update
    void Start()
    {
        ResetDescription();
    }

    public void SetAttackDescription(int attackNumber)
    {
        if(tm == null)
            tm = GameObject.FindGameObjectWithTag("TurnManager").GetComponent<TurnManager>();
        PlayerActor CurrentActor = tm.CurrentPlayerActor; // Get current player actor from turn manager
        description.text = CurrentActor.GetAbilityAtIndex(attackNumber).Description;
    }

    public void SetHealDescription(int healNumber)
    {
        if (tm == null)
            tm = GameObject.FindGameObjectWithTag("TurnManager").GetComponent<TurnManager>();
        PlayerActor CurrentActor = tm.CurrentPlayerActor; // Get current player actor from turn manager
        description.text = CurrentActor.hui.GetHealAtIndex(healNumber).Description; // Get description from heal UI
    }

    public void ResetDescription()
    {
        if (description != null)
            description.text = "";
        else
            Debug.LogError("DescriptionUI's text object is null!");
    }
}
