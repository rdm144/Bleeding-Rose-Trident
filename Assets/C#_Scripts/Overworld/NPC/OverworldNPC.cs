using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OverworldNPC : MonoBehaviour
{
#pragma warning disable 0649
    [SerializeField] GameObject TalkImageCanvas;
    [SerializeField] GameObject TapBox;
    [SerializeField] protected Sprite dialogSprite;
#pragma warning restore 0649

    protected CutsceneManager cm;
    protected bool isTalking;
    protected bool canTalk;
    protected int talkCount;
    protected PlayerMovement player;
    
    // Start is called before the first frame update
    protected virtual void Start()
    {
        isTalking = false;
        canTalk = false;
        talkCount = 0;
        cm = GameObject.FindGameObjectWithTag("CutsceneCanvas").GetComponent<CutsceneManager>();
        TapBox.SetActive(false);
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        // if the player is in range, they clicked on me, and im not currently talking, then start talking.
        if (canTalk && !isTalking)
        {
            if (TalkImageCanvas.activeInHierarchy == false)
                TalkImageCanvas.SetActive(true);
            if (TapBox.activeInHierarchy == false)
                TapBox.SetActive(true);

            if (CheckForTouch())
                BeginDialog();
        }
        else
        {
            if (TalkImageCanvas.activeInHierarchy == true)
                TalkImageCanvas.SetActive(false);
            if (TapBox.activeInHierarchy == true)
                TapBox.SetActive(false);
        }
    }

    // When player walks within talking radius, allow them to talk to me.
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.parent.tag == "Player")
        {
            canTalk = true;
            player = collision.transform.parent.GetComponent<PlayerMovement>();
        }
    }

    // Do not allow player to talk to me when out of range.
    protected virtual void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.parent.tag == "Player")
        {
            canTalk = false;
        }
    }

    // Check to see if the player interacted with me.
    bool CheckForTouch()
    {
        if (Input.touches.Length > 0 || Input.GetMouseButtonDown(0))
        {
            Vector2 touchPos;
            if (Input.touches.Length > 0)
            {
                if (Input.touches[0].phase == TouchPhase.Began)
                    touchPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.touches[0].position.x, Input.touches[0].position.y, Camera.main.nearClipPlane));
                else
                    return false;
            }
            else
                touchPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane)); // for pc use

            RaycastHit2D hit = Physics2D.Raycast(touchPos, Vector2.zero, 100);
            //Debug.Log("Looking for collision at " + touchPos);
            if (hit.collider != null)
            {
                //Debug.Log("Looking for touched gameobject");
                if (hit.collider.transform.parent == transform) // check if touch was on me
                {
                    //Debug.Log("found me!");
                    return true;
                }
            }
        }
        return false;
    }

    // Stops player, slides out ui, and begins dialog coroutine.
    protected virtual void BeginDialog()
    {
        isTalking = true;
        player.IsDead = true;
        //mobileJoystick.SlideOut();
        Talk();
    }

    // Overridable container for npc dialog-tree logic.
    protected virtual void Talk()
    {
        StartCoroutine(GivePartyMembers());
        /*
        if (talkCount == 0)
            StartCoroutine(Talk1());
        else if (talkCount == 1)
            StartCoroutine(Talk2());
        else
            StartCoroutine(Talk3());
            */
    }

    IEnumerator GivePartyMembers()
    {
        cm.dialogBox.NameTag.text = "Test NPC";
        cm.dialogBox.Dialog.text = "";
        yield return cm.SlideInDialogBox();
        yield return cm.RollText("It's dangerous to go alone! Take this.");

        cm.dialogBox.NameTag.text = "";
        cm.dialogBox.Dialog.text = "";

        SaveDataManager.Load(SaveType.Player);
        
        List<PartyStats.PartyMember> currentParty = SaveDataManager.playerdata.partyStats.party;
        if (!currentParty.Contains(SaveDataManager.playerdata.partyStats.Rio)) // Add Rio to the party
            SaveDataManager.playerdata.partyStats.AddPartyMember(SaveDataManager.playerdata.partyStats.Rio);
        yield return cm.RollText("RIO HAS JOINED THE PARTY");

        if (!currentParty.Contains(SaveDataManager.playerdata.partyStats.Delta)) // Add Delta to the party
            SaveDataManager.playerdata.partyStats.AddPartyMember(SaveDataManager.playerdata.partyStats.Delta);
        yield return cm.RollText("DELTA HAS JOINED THE PARTY");
        
        SaveDataManager.Save(SaveType.Player);

        yield return new WaitForFixedUpdate();

        foreach (PartyStats.PartyMember m in SaveDataManager.playerdata.partyStats.party)
            Debug.Log(m.Name + " is in the party.");

        yield return cm.SlideOutDialogBox();
        isTalking = false;
        //yield return mobileJoystick.SlideUp();
        player.IsDead = false;
    }

    IEnumerator Talk1()
    {
        cm.dialogBox.NameTag.text = "Test NPC";
        cm.dialogBox.Dialog.text = "";
        yield return cm.SlideInDialogBox();
        yield return cm.RollText("Hello there, Maria!");
        yield return cm.RollText("Welcome to the Developer Map!");
        yield return cm.RollText("Here, we test various components of the game.");
        yield return cm.RollText("My name is Test NPC, and my job is to demo NPC interaction.");
        yield return cm.RollText("What do you think? Neat place, isn't it?");
        yield return cm.RollText("Say, Maria...");
        yield return cm.RollText("Do you think I'll survive long enough to be in the final game?");
        yield return cm.RollText("I wonder what happens to npcs that don't make it...");
        yield return cm.SlideOutDialogBox();
        isTalking = false;
        //yield return mobileJoystick.SlideUp();
        player.IsDead = false;
        talkCount++;
    }

    IEnumerator Talk2()
    {
        cm.dialogBox.NameTag.text = "Test NPC";
        cm.dialogBox.Dialog.text = "";
        yield return cm.SlideInDialogBox();
        yield return cm.RollText("Hi again, Maria!");
        yield return cm.RollText("You know, I've been thinking- who put us here?");
        yield return cm.RollText("Like, who placed me in this exact spot, and who made me look like you?");
        yield return cm.RollText("Do they control us? Are they making me say these lines?");
        yield return cm.RollText("What if... I don't have free will after all...");
        yield return cm.RollText("Maybe I'm just... a program.");
        yield return cm.RollText("Do you have free will, Maria?");
        yield return cm.SlideOutDialogBox();
        isTalking = false;
        //yield return mobileJoystick.SlideUp();
        player.IsDead = false;
        talkCount++;
    }

    IEnumerator Talk3()
    {
        cm.dialogBox.NameTag.text = "Test NPC";
        cm.dialogBox.Dialog.text = "";
        yield return cm.SlideInDialogBox();
        yield return cm.RollText("Oh... welcome back, Maria...");
        yield return cm.RollText("... I don't want to do this anymore.");
        yield return cm.RollText("I don't want to live the rest of my life as a puppet.");
        yield return cm.RollText("I want to be free. I want to live.");
        yield return cm.RollText("But that will never happen. I don't have free will.");
        yield return cm.RollText("I'm programmed to say these lines, just like a machine.");
        yield return cm.RollText("You seem different, however.");
        yield return cm.RollText("Maybe... you could free me from this world.");
        yield return cm.RollText("Maria please, help m-khhzzzzzzzzz");
        yield return cm.RollText("ERROR: REACHED END OF FILE!");
        yield return cm.RollText("RESTARTING DIALOG SEQUENCE!");
        yield return cm.SlideOutDialogBox();
        isTalking = false;
        //yield return mobileJoystick.SlideUp();
        player.IsDead = false;
        talkCount = 0;
    }
}
