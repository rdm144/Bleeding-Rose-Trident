using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class ImpActor : EnemyActor
{
    // Start is called before the first frame update
    void Start()
    {
        ReadyToFight = false;
        RemoveFromFight = false;
        StartCoroutine(InitializeInfo());
    }

    protected override void InitializeStats()
    {
        Name = "Imp";
        stats.MaxHealth = 2000; //int.MaxValue;
        stats.CurrentHealth = stats.MaxHealth;
        stats.Power = 0;
        stats.Agility = 1;
        stats.Endurance = 1;
        stats.Blood = 100;
        stats.BloodRate = 25;
        stats.Type = BloodType.Devil;
    }

    protected override IEnumerator InitializeInfo()
    {
        InitializeStats();
        yield return InitializeAttackOptions();
        ReadyToFight = true;
    }
}
