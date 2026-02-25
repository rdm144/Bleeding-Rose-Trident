using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class AlexActor : PlayerActor
{
    // Start is called before the first frame update
    void Start()
    {
        Name = "Alex";
        InitializeStats();
        //PlayerActorStart();
        //StartCoroutine(InitializeAttackOptions());
    }

    protected override void InitializeStats()
    {
        stats.MaxHealth = 25;
        stats.CurrentHealth = 25;
        stats.Power = 7;
        stats.Agility = 10;
        stats.Endurance = 5;
        stats.Blood = 50;
        stats.BloodRate = 15;
        stats.Type = BloodType.Devil;
    }
    /*
    IEnumerator InitializeAttackOptions()
    {
        string abilityName = "BasicAttack"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(abilityName, transform); // Instantiate ability prefab
        Attack = transform.Find(abilityName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab
        aui.SetButtonInfo(AttackButtonType.Attack, Attack.Name, Attack.Cost); // put ability info into attack slot
        Attack.User = this;

        abilityName = "Viper Rush"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(abilityName, transform); // Instantiate ability prefab
        Skill1 = transform.Find(abilityName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab
        aui.SetButtonInfo(AttackButtonType.Skill1, Skill1.Name, Skill1.Cost); // put ability info into skill1 slot
        Skill1.User = this;

        MyAbilities = new Ability[] { Attack, Skill1, Skill2 , Super };
        AttacksInitialized = true;
    }
    */
}