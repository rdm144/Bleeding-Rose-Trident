using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealTeam : Ability
{
    TurnManager tm;
    // Start is called before the first frame update
    void Start()
    {
        Cost = 30;
        Name = "Heal Team";
        Description = "Partially resores the entire party's HP.";
        Type = BloodType.Solar;
        IsSupport = true;
        tm = GameObject.FindGameObjectWithTag("TurnManager").GetComponent<TurnManager>();
    }

    public override IEnumerator Play()
    {
        if (DamageCanvas == null)
            yield return InitializeDamageCanvas();
        //Debug.Log(User.Name + " used " + Name);

        yield return new WaitForSeconds(0.2f);

        if (Target.tag.Equals("Enemy")) // Get a list of targets from turn manager
            Targets = tm.EnemyList.ToArray();
        else
            Targets = tm.PlayerList.ToArray();

        float SpendableBP = User.stats.Blood / Targets.Length;
        foreach (Actor a in Targets)
        {
            //Debug.Log("----- Trying to heal " + a.Name + " -----");
            if(a.stats.CurrentStatus != Status.Dead)
            {
                //Debug.Log("Spendable BP = " + SpendableBP);
                float MissingHP = a.stats.MaxHealth - a.stats.CurrentHealth; // Calculate DeltaHP
                //Debug.Log("MissingHP = " + MissingHP);
                float MissingHPPercentage = MissingHP * 100 / a.stats.MaxHealth; // Calculate missing HP percentage
                //Debug.Log("MissingHPPercentage = " + MissingHPPercentage);
                float HealPercentage = Mathf.Clamp(SpendableBP, 0, MissingHPPercentage); // Clamp HealAmountPercentage with MissingHPPercentage
                //Debug.Log("HealPercentage = " + HealPercentage);
                int HealAmount = (int)(HealPercentage * a.stats.MaxHealth / 100); // Calculate HP to heal
                //Debug.Log("HealAmount = " + HealAmount);
                HealAmount = Mathf.Clamp(HealAmount, 0, a.stats.MaxHealth); // Last minute clamp, in case something goes wrong
                //Debug.Log("Clamped HealAmount = " + HealAmount);
                a.TakeDamage(-1 * HealAmount); // Heal Target
                User.stats.Blood -= (int)HealPercentage; // Drain User's BP
                yield return DisplayText(HealAmount, a); // Display the HP gain
            }
        }
        
        if (User.GetComponent<PlayerActor>() != null) // Update the User's BP meter
            User.GetComponent<PlayerActor>().UpdateMeters();

        yield return new WaitForSeconds(0.2f);
        User.AbilityFinished = true;
    }
}
