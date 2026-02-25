using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCube : OverworldNPC
{
#pragma warning disable 0649
    [SerializeField] EnemyTracker et;
#pragma warning restore 0649

    protected override void Talk()
    {
        if(et.Enemies.Count - et.DeadEnemies.Count > 0)
            StartCoroutine(Talk1());
        else
            StartCoroutine(Talk2());
    }

    IEnumerator Talk1()
    {
        cm.dialogBox.NameTag.text = "Test Cube";
        cm.dialogBox.Dialog.text = "";
        yield return cm.SlideInDialogBox();
        yield return cm.RollText("SCANNING POTENTIAL THREATS...");
        yield return cm.RollText("ERROR: " + (et.Enemies.Count - et.DeadEnemies.Count).ToString() + " DEMONS REMAIN.");
        yield return cm.RollText("ALL NEARBY THREATS MUST BE ELIMINATED.");
        yield return cm.SlideOutDialogBox();
        isTalking = false;
        player.IsDead = false;
    }

    IEnumerator Talk2()
    {
        cm.dialogBox.NameTag.text = "Test Cube";
        cm.dialogBox.Dialog.text = "";
        yield return cm.SlideInDialogBox();
        yield return cm.RollText("SCANNING POTENTIAL THREATS...");
        yield return cm.RollText("NO DEMONS FOUND. ACCESS GRANTED.");
        yield return cm.SlideOutDialogBox();
        isTalking = false;
        player.IsDead = false;

        transform.root.gameObject.SetActive(false);
    }
}
