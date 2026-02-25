using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class MariaActor : PlayerActor
{
    // Start is called before the first frame update
    void Start()
    {
        Name = "Maria";
        InitializeStats();
        //PlayerActorStart();
        //StartCoroutine(InitializeAttackOptions());
    }

    protected override void InitializeStats()
    {
        stats.MaxHealth = 40;
        stats.CurrentHealth = 40;
        stats.Power = 5;
        stats.Agility = 7;
        stats.Endurance = 10;
        stats.Blood = 50;
        stats.BloodRate = 33;
        stats.Type = BloodType.Solar;
    }

    /*
    IEnumerator InitializeAttackOptions()
    {
        string abilityName = "BasicAttack"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(abilityName, transform); // Instantiate ability prefab
        Skill1 = transform.Find(abilityName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab
        aui.SetButtonInfo(AttackButtonType.Skill1, Skill1.Name, Skill1.Cost); // put ability info into attack slot
        Skill1.User = this;
        
        abilityName = "Transfusion"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(abilityName, transform); // Instantiate ability prefab
        Skill2 = transform.Find(abilityName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab
        aui.SetButtonInfo(AttackButtonType.Skill2, Skill2.Name, Skill2.Cost); // put ability info into skill1 slot
        Skill2.User = this;
        
        MyAbilities = new Ability[] { Skill1, Skill2, Skill3, Skill4 };
        AttacksInitialized = true;
    }
    */
}