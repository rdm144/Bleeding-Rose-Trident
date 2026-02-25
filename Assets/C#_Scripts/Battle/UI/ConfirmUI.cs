using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmUI : BottomUI
{
#pragma warning disable 0649
    [SerializeField] public BottomUI botUI;
    [SerializeField] public Button UseButton;
#pragma warning restore 0649

    TurnManager tm;
    int ChosenAttackNumber;
    int ChosenHealNumber;

    private void Start()
    {
        ResetUI();
    }

    // Set the attack number from a selected attack button
    public void SetAttackNumber(int AttackNumber)
    {
        ChosenAttackNumber = AttackNumber;
        if (UseButton != null)
            UseButton.interactable = true;
        else
            Debug.LogError("ConfirmUI's UseButton is not assigned!");
    }

    public void SetHealNumber(int healNumber)
    {
        ChosenHealNumber = healNumber;
        if (UseButton != null)
            UseButton.interactable = true;
        else
            Debug.LogError("ConfirmUI's UseButton is not assigned!");
    }

    // Open the ConfirmUI, if it is closed.
    public void OpenConfirmUI()
    {
        if(!IsOpen)
        {
            SlideIn(); // lerp this in
            if (botUI != null)
                botUI.SlideOut(); // lerp bot ui out
            else
                Debug.LogError("ConfirmUI's BottomUI is not assigned!");

            Use(); // Hacky way to skip skill confirmation and go straight to targeting.
        }
    }

    // Alert the current PlayerActor of the selected attack.
    public void Use()
    {
        if(ChosenAttackNumber > -1)
        {
            if(tm == null)
                tm = GameObject.FindGameObjectWithTag("TurnManager").GetComponent<TurnManager>();
            PlayerActor CurrentActor = tm.CurrentPlayerActor; // Get current player actor from turn manager
            CurrentActor.PickedAttack(ChosenAttackNumber); // Tell the player actor which attack was chosen
        }
        else if(ChosenHealNumber > -1)
        {
            if (tm == null)
                tm = GameObject.FindGameObjectWithTag("TurnManager").GetComponent<TurnManager>();
            PlayerActor CurrentActor = tm.CurrentPlayerActor; // Get current player actor from turn manager
            CurrentActor.PickedHeal(CurrentActor.hui.GetHealAtIndex(ChosenHealNumber)); // Tell the player actor which heal was chosen
        }
    }

    // Return to the BottomUI
    public void Cancel()
    {
        SlideOut(); // lerp this out
        if(botUI != null)
            botUI.SlideIn(); // lerp bot ui in
        else
            Debug.LogError("ConfirmUI's BottomUI is not assigned!");
        
        ResetUI();
        if (tm == null)
            tm = GameObject.FindGameObjectWithTag("TurnManager").GetComponent<TurnManager>();
        PlayerActor CurrentActor = tm.CurrentPlayerActor; // Get current player actor from turn manager
        CurrentActor.aui.Open(); // Return to the attack menu
        CurrentActor.hui.Close();
        CurrentActor.ResetPickedAttack(); // Reset the currently chosen attack
    }

    // Dims all party members except for the currently active one
    public void DimPartyMembers()
    {
        if (tm == null)
            tm = GameObject.FindGameObjectWithTag("TurnManager").GetComponent<TurnManager>();
        PlayerActor CurrentActor = tm.CurrentPlayerActor; // Get current player actor from turn manager
        foreach(PlayerActor p in tm.PlayerList)
        {
            if (p != CurrentActor)
                p.BecomeDim();
            else
                p.BecomeClear();
        }
    }

    // Reset the attack number and the UseButton's interactability
    private void ResetUI()
    {
        ChosenAttackNumber = -1; // Reset chosen attack number
        ChosenHealNumber = -1; // Reset chosen heal number
        if (UseButton != null)
            UseButton.interactable = false;
        else
            Debug.LogError("ConfirmUI's UseButton is not assigned!");
    }
}