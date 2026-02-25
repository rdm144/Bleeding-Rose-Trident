using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViperRush : Ability
{
#pragma warning disable 0649
    [SerializeField] Animator SlashSpark1;
    [SerializeField] Animator SlashSpark2;
    [SerializeField] Animator SlashSpark3;
    [SerializeField] Animator SlashSpark4;
    [SerializeField] Animator SlashSpark5;
#pragma warning restore 0649

    void Start()
    {
        Cost = 20;
        Name = "Viper Rush";
        Type = BloodType.Devil;
        Rank = AttackRank.Weak;
        IsSupport = false;
        Description = "Weak Devil damage to a single enemy 5 times. May inflict Poison.";
        ResetSlashSparks();
    }

    void ResetSlashSparks()
    {
        SlashSpark1.enabled = false;
        SlashSpark2.enabled = false;
        SlashSpark3.enabled = false;
        SlashSpark4.enabled = false;
        SlashSpark5.enabled = false;

        SlashSpark1.gameObject.GetComponent<SpriteRenderer>().sprite = null;
        SlashSpark2.gameObject.GetComponent<SpriteRenderer>().sprite = null;
        SlashSpark3.gameObject.GetComponent<SpriteRenderer>().sprite = null;
        SlashSpark4.gameObject.GetComponent<SpriteRenderer>().sprite = null;
        SlashSpark5.gameObject.GetComponent<SpriteRenderer>().sprite = null;
    }

    public override IEnumerator Play()
    {
        Debug.Log(User.Name + " used " + Name + " on " + Target.Name);
        
        yield return new WaitForSeconds(0.2f);

        yield return Attack(SlashSpark1, Target.transform.position, 1); // mid
        yield return Attack(SlashSpark2, Target.transform.position + Vector3.up * 0.5f, 1); // bot
        yield return Attack(SlashSpark3, Target.transform.position - Vector3.up * 0.5f, 1); // top

        yield return new WaitForSeconds(0.2f);

        StartCoroutine(Attack(SlashSpark4, Target.transform.position + Vector3.up * 0.33f, 2)); // double
        yield return new WaitForSeconds(0.1f);
        yield return Attack(SlashSpark5, Target.transform.position - Vector3.up * 0.33f, 2); // double
        User.stats.Blood -= Cost;
        if (User.GetComponent<PlayerActor>() != null)
            User.GetComponent<PlayerActor>().UpdateMeters();
        yield return new WaitForSeconds(0.2f);
        User.AbilityFinished = true;
    }

    IEnumerator Attack(Animator slashSpark, Vector2 position, int multiplier)
    {
        if (!AttackMissed())
        {
            int FinalDMG = CalculateDamage(User.stats.Power, User.stats.Blood, Target.stats.Endurance);
            FinalDMG *= multiplier;
            slashSpark.transform.position = position;
            slashSpark.enabled = true;
            slashSpark.Play("SlashSpark", 0, 0);

            Target.TakeDamage(FinalDMG);
            Target.InflictStatus(Status.Poisoned);
            yield return DisplayText(FinalDMG);

            yield return new WaitForSeconds(slashSpark.GetCurrentAnimatorClipInfo(0)[0].clip.averageDuration);
            slashSpark.enabled = false;
            slashSpark.gameObject.GetComponent<SpriteRenderer>().sprite = null;
        }
        else
        {
            Debug.Log(User.Name + " missed!");
            yield return DisplayText("Miss!");
        }
    }
}
