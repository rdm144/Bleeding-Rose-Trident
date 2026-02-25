using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicAttack : Ability
{
#pragma warning disable 0649
    [SerializeField] Animator SlashSparkAnim;
#pragma warning restore 0649

    void Start()
    {
        Cost = 0;
        Name = "Basic Attack";
        Type = BloodType.Neutral;
        Rank = AttackRank.Weak;
        Description = "Weak Neutral damage to a single enemy.";
        IsSupport = false;
        SlashSparkAnim.enabled = false;
        SlashSparkAnim.gameObject.GetComponent<SpriteRenderer>().sprite = null;
    }

    public override IEnumerator Play()
    {
        //Debug.Log(User.Name + " used Basic Attack on " + Target.Name);
        SlashSparkAnim.transform.position = Target.transform.position;
        yield return new WaitForSeconds(0.2f);
        if (!AttackMissed())
        {
            int FinalDMG = CalculateDamage(User.stats.Power, User.stats.Blood, Target.stats.Endurance);
            User.stats.Blood -= Cost;
            if (User.GetComponent<PlayerActor>() != null)
                User.GetComponent<PlayerActor>().UpdateMeters();
            SlashSparkAnim.enabled = true;
            SlashSparkAnim.Play("SlashSpark", 0, 0);
            // Debug.Log(SlashSparkAnim.GetCurrentAnimatorClipInfo(0)[0].clip.averageDuration);
            yield return new WaitForSeconds(SlashSparkAnim.GetCurrentAnimatorClipInfo(0)[0].clip.averageDuration);

            Target.TakeDamage(FinalDMG);
            yield return DisplayText(FinalDMG);

            SlashSparkAnim.enabled = false;
            SlashSparkAnim.gameObject.GetComponent<SpriteRenderer>().sprite = null;
        }
        else
        {
            //Debug.Log(User.Name + " missed!");
            yield return DisplayText("Miss!");
        }
            
        yield return new WaitForSeconds(0.2f);
        User.AbilityFinished = true;
    }
}
