using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class EnemyActor : Actor
{
    protected Ability[] MyAbilities;

    Ability ChosenAttack;
    Actor ChosenActor;

    protected bool AttacksInitialized;

    void Start()
    {
        ReadyToFight = false;
        RemoveFromFight = false;
        StartCoroutine(InitializeInfo());
    }

    protected override void InitializeStats()
    {
        Name = "Default Enemy";
        stats.MaxHealth = 1000;
        stats.CurrentHealth = 1000;
        stats.Agility = 100;
        stats.Blood = 50;
        stats.BloodRate = 25;
        stats.Endurance = 100;
        stats.Power = 100;
        stats.Type = BloodType.Devil;
    }

    protected virtual IEnumerator InitializeAttackOptions()
    {
        Ability Skill1;

        string attackName = "BasicAttack"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(attackName, transform); // Instantiate attack prefab
        Skill1 = transform.Find(attackName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab
        Skill1.User = this;

        MyAbilities = new Ability[] { Skill1 };
        AttacksInitialized = true;
    }

    protected override IEnumerator TurnAction()
    {
        yield return new WaitForFixedUpdate(); // Wait a bit in case of fast start
        yield return new WaitUntil(() => AttacksInitialized == true);
        Debug.Log(Name + "'s turn!");
        stats.Blood += stats.BloodRate; // build blood
        ChoseAbility(); // pick an ability
        ChoseTarget(); // pick a target
        ChosenAttack.Begin(); // Activate attack
        yield return new WaitUntil(() => AbilityFinished == true); // Wait for ability to finish
        AbilityFinished = false;
        EndTurn();
    }

    // AI fuzzy logic for determining what ability to use
    protected virtual void ChoseAbility()
    {
        // Prefer attacks when at low heath
        // Prefer buffs/debuffs when at high health

        // Default will choose abilities at random
        ChosenAttack = MyAbilities[0];
    }

    // AI fuzzy logic for determining what character to target
    protected virtual void ChoseTarget()
    {
        // Prefer different targets
        // if debuffing, prefer higher hp targets
        // if normal attacking, prefer low hp characters
        // if supering, prefer higher hp characters

        // Default will choose targets at random
        List<Actor> targetList = tm.PlayerList;
        ChosenActor = targetList[Random.Range(0, targetList.Count)];
        ChosenAttack.Target = ChosenActor;
    }
}
