using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class DanielAlterActor : EnemyActor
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
        Name = "Daniel -Alter-";
        stats.MaxHealth = 1000;
        stats.CurrentHealth = 1000;
        stats.Power = 1;
        stats.Agility = 4;
        stats.Endurance = 15;
        stats.Blood = 100;
        stats.BloodRate = 100;
        stats.Type = BloodType.Solar;
    }

    protected override IEnumerator InitializeInfo()
    {
        InitializeStats();
        yield return InitializeAttackOptions();
        ReadyToFight = true;
    }
}