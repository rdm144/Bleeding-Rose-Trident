using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DanielAlterNPC : OverworldNPC
{
    protected override void Start()
    {
        cm = GameObject.FindGameObjectWithTag("CutsceneCanvas").GetComponent<CutsceneManager>();
    }

    protected override void Update()
    {

    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.parent.tag == "Player")
        {
            player = collision.transform.parent.GetComponent<PlayerMovement>();
            BeginDialog();
        }
    }

    protected override void Talk()
    {
        StartCoroutine(Talk1());
    }

    IEnumerator MoveSpriteUpRight(Transform t, Vector2 targetPos, float speed)
    {
        //Debug.Log("current position : " + t.position + " Target: " + targetPos);
        while(t.position.x < targetPos.x)
        {
            t.position = Vector3.MoveTowards(t.position, targetPos, speed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        t.position = targetPos;
    }

    IEnumerator LerpMove(Rigidbody2D rb, Vector3 targetPos, float speed)
    {
        //Debug.Log("current position : " + t.position + " Target: " + targetPos);
        while (rb.position.x < targetPos.x - 0.03f)
        {
            Vector3 direction = targetPos - rb.transform.position;
            rb.linearVelocity = (direction * Time.fixedDeltaTime * speed);
            yield return new WaitForFixedUpdate();
        }
        //rb.position = targetPos;
        rb.linearVelocity = Vector3.zero;
    }

    IEnumerator Talk1()
    {
        // Player runs up to statue
        player.virtualJoystick.GetComponent<MoveJoystick>().SlideOut();
        Animator playerAnim = player.GetComponentInChildren<Animator>();
        playerAnim.GetComponent<SpriteRenderer>().flipX = false;
        playerAnim.SetLayerWeight(0, 1);
        playerAnim.SetLayerWeight(1, 0);
        playerAnim.SetInteger("VerticalAxis", 1);
        playerAnim.SetInteger("HorizontalAxis", 1);
        yield return new WaitForSeconds(0.5f);

        playerAnim.SetLayerWeight(0, 0);
        playerAnim.SetLayerWeight(1, 1);
        yield return MoveSpriteUpRight(player.gameObject.transform, new Vector2(26, 16), 2.5f); // run to 26, 16 at RUNSPEED
        
        playerAnim.SetLayerWeight(0, 1);
        playerAnim.SetLayerWeight(1, 0);

        Camera cam = Camera.main;
        cam.GetComponent<FollowPlayer>().enabled = false;
        cam.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        yield return LerpMove(cam.GetComponent<Rigidbody2D>(), new Vector3(27f, 16.5f, cam.transform.position.z), 150);
        yield return new WaitForSeconds(0.75f);

        cm.dialogBox.NameTag.text = "Daniel -Alter-";
        cm.dialogBox.Dialog.text = "";
        cm.dialogBox.RightSprite.sprite = dialogSprite;
        yield return cm.SlideInDialogBox();
        yield return cm.FadeOpaque(cm.dialogBox.RightSprite, 0.25f);
        yield return cm.RollText("Fate has brought to me yet another unfortunate soul.");
        yield return cm.RollText("Everything is predetermined.");
        yield return cm.RollText("Your path here has been inscribed amongst the stars for eons.");
        yield return cm.RollText("And so too was the outcome of this battle.");
        yield return cm.RollText("I will not hold back, for the cosmos prevents me so.");
        yield return cm.RollText("Now step forward, and embrace the role fate has set upon you.");
        yield return cm.RollText("Everything is predetermined.");
        yield return cm.FadeTransparent(cm.dialogBox.RightSprite, 0.25f);
        yield return cm.SlideOutDialogBox();
        yield return new WaitForSeconds(0.25f);
        OverworldBoss owb = GetComponent<OverworldBoss>();
        owb.RespawnLoc = new Vector2(12, 9);
        owb.StartTransition();
    }
}
