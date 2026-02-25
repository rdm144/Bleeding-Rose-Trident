using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class YuukiActor : PlayerActor
{
    // Start is called before the first frame update
    void Start()
    {
        Name = "Yuuki";
        InitializeStats();
        //PlayerActorStart();
        //StartCoroutine(InitializeAttackOptions());
    }

    protected override void InitializeStats()
    {
        stats.MaxHealth = 30;
        stats.CurrentHealth = 30;
        stats.Power = 10;
        stats.Agility = 5;
        stats.Endurance = 7;
        stats.Blood = 50;
        stats.BloodRate = 25;
        stats.Type = BloodType.Cyber;
    }

    /*
    IEnumerator InitializeAttackOptions()
    {
        string abilityName = "BasicAttack"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(abilityName, transform); // Instantiate ability prefab
        Attack = transform.Find(abilityName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab
        aui.SetButtonInfo(AttackButtonType.Attack, Attack.Name, Attack.Cost); // put ability info into attack slot
        Attack.User = this;

        abilityName = "Neutrino Flash"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(abilityName, transform); // Instantiate ability prefab
        Skill1 = transform.Find(abilityName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab
        aui.SetButtonInfo(AttackButtonType.Skill1, Skill1.Name, Skill1.Cost); // put ability info into attack slot
        Skill1.User = this;

        MyAbilities = new Ability[] { Attack, Skill1, Skill2, Super };
        AttacksInitialized = true;
    }
    */
}