using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeutrinoFlash : Ability
{
#pragma warning disable 0649
    [SerializeField] Animator HitSpark;
#pragma warning restore 0649

    // Start is called before the first frame update
    void Start()
    {
        Name = "Neutrino Flash";
        Type = BloodType.Cyber;
        Rank = AttackRank.Strong;
        Cost = 40;
        IsSupport = false;
        Description = "Strong Cyber damage to a single enemy.";
        HitSpark.enabled = false;
        HitSpark.gameObject.GetComponent<SpriteRenderer>().sprite = null;
    }

    public override IEnumerator Play()
    {
        Debug.Log(User.Name + " used " + Name + " on " + Target.Name);

        yield return new WaitForSeconds(0.2f);

        if (!AttackMissed())
        {
            int FinalDMG = CalculateDamage(User.stats.Power, User.stats.Blood, Target.stats.Endurance);
            HitSpark.transform.position = Target.transform.position;
            HitSpark.enabled = true;
            HitSpark.Play("Flash", 0, 0);
            yield return new WaitForSeconds(HitSpark.GetCurrentAnimatorClipInfo(0)[0].clip.averageDuration);

            Target.TakeDamage(FinalDMG);

            User.stats.Blood -= Cost;
            if (User.GetComponent<PlayerActor>() != null)
                User.GetComponent<PlayerActor>().UpdateMeters();

            yield return DisplayText(FinalDMG);

            HitSpark.Play("Explode", 0, 0);
            yield return new WaitForSeconds(HitSpark.GetCurrentAnimatorClipInfo(0)[0].clip.averageDuration);

            HitSpark.enabled = false;
            HitSpark.gameObject.GetComponent<SpriteRenderer>().sprite = null;
        }
        else
        {
            Debug.Log(User.Name + " missed!");
            yield return DisplayText("Miss!");
        }

        yield return new WaitForSeconds(0.2f);
        User.AbilityFinished = true;
    }
}
