using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Transfusion : Ability
{
    // Start is called before the first frame update
    void Start()
    {
        Cost = 100;
        Name = "Transfusion";
        Type = BloodType.Devil;
        Description = "Transfer BP to a single ally.";
        IsSupport = true;
    }

    public override IEnumerator Play()
    {
        //Debug.Log(User.Name + " used " + Name);

        if (DamageCanvas == null)
            yield return InitializeDamageCanvas();
        
        yield return new WaitForSeconds(0.2f);

        int XferAmount = 0;

        if(User != Target) // Do nothing if transfering to self
        {
            int NeededBlood = 100 - Target.stats.Blood; // Get target's missing blood amount
            int XferableBlood = User.stats.Blood; // Get User's blood amount
            if (NeededBlood > XferableBlood) // Determine the amount needed to transfer
                XferAmount = XferableBlood;
            else
                XferAmount = NeededBlood;

            XferAmount = Mathf.Clamp(XferAmount, 0, 100); // Last minute clamp, in case something goes wrong

            User.stats.Blood -= XferAmount; // Remove BP from User
            Target.stats.Blood += XferAmount; // Add BP to Target
        }

        yield return DisplayText("+" + XferAmount + "% BP");

        if (User.GetComponent<PlayerActor>() != null)
            User.GetComponent<PlayerActor>().UpdateMeters();
        if (Target.GetComponent<PlayerActor>() != null)
            Target.GetComponent<PlayerActor>().UpdateMeters();

        yield return new WaitForSeconds(0.2f);
        User.AbilityFinished = true;
    }
}
