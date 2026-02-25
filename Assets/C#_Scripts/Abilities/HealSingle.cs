using System.Collections;
using UnityEngine;

public class HealSingle : Ability
{
    // Start is called before the first frame update
    void Start()
    {
        Cost = 25;
        Name = "Heal Single";
        Description = "Resores a single ally's HP.";
        Type = BloodType.Solar;
        IsSupport = true;
    }

    public override IEnumerator Play()
    {
        //Debug.Log(User.Name + " used " + Name);

        if (DamageCanvas == null)
            yield return InitializeDamageCanvas();

        yield return new WaitForSeconds(0.2f);

        float MissingHP = Target.stats.MaxHealth - Target.stats.CurrentHealth; // Calculate DeltaHP
        float MissingHPPercentage = MissingHP * 100 / Target.stats.MaxHealth; // Calculate missing HP percentage
        float HealPercentage = Mathf.Clamp(User.stats.Blood, 0, MissingHPPercentage); // Clamp HealAmountPercentage with MissingHPPercentage
        int HealAmount = (int)(HealPercentage * Target.stats.MaxHealth / 100); // Calculate HP to heal

        // MATH CHECK: Target HP: 175 HP / 200 HP. User BP: 10%.
        // MissingHP = 200 HP - 175 HP = 25 HP.
        // MissingHP% = 25 HP * 100% / 200 HP = 12.5%.
        // Heal% = clamp( 10%, 0%, 12.5% ) = 10%.
        // HealAmount = 10% * 200 HP / 100% = 20 HP.

        HealAmount = Mathf.Clamp(HealAmount, 0, Target.stats.MaxHealth); // Last minute clamp, in case something goes wrong
        Target.TakeDamage(-1 * HealAmount); // Heal Target
        User.stats.Blood -= (int)HealPercentage; // Drain User's BP
        yield return DisplayText(HealAmount); // Display the HP gain

        if (User.GetComponent<PlayerActor>() != null) // Update the User's BP meter
            User.GetComponent<PlayerActor>().UpdateMeters();
        yield return new WaitForSeconds(0.2f);
        User.AbilityFinished = true;
    }
}