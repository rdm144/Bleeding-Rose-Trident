using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerActor : Actor
{
#pragma warning disable 0649
    [SerializeField] public AttackUI aui;
    [SerializeField] public BottomUI bui;
    [SerializeField] public ConfirmUI cui;
    [SerializeField] public HealUI hui;
    [SerializeField] public SpriteRenderer mySprite;
#pragma warning restore 0649

    private SpriteRenderer Dim;
    private Color dimColor = new Color(0.2f, 0.2f, 0.2f, 0.9f);
    private Color clearColor = new Color(0.2f, 0.2f, 0.2f, 0f);
    private const float COLOR_LERP_SPEED = 20;
    protected bool AttackChosen;
    protected bool TargetChosen;
    protected bool IsTargetingEnemies;
    public bool AttacksInitialized;
    protected HpBar hpBar;
    protected HpBar bpBar;
    protected Text NameTag;
    protected Ability Skill1;
    protected Ability Skill2;
    protected Ability Skill3;
    protected Ability Skill4;
    protected Ability[] MyAbilities;

    Ability ChosenAttack;

    public Ability GetAbilityAtIndex(int index)
    {
        if (index >= 0 && index < MyAbilities.Length)
            return MyAbilities[index];
        else
        {
            Debug.LogError("Player cannot return ability at index: " + index);
            return new Ability(); // pretty sure this isn't allowed by a monobehaviour
        }
    }

    private void Start()
    {
        ReadyToFight = false;
        RemoveFromFight = false;
        AttackChosen = false;
        TargetChosen = false;
        AttacksInitialized = false;

        StartCoroutine(InitializeInfo());
    }

    #region Initialization Functions
    protected override IEnumerator InitializeInfo()
    {
        PartyStats.PartyMember MyInfo = LoadStatInfo(); // Load party member information from save file
        if (MyInfo != null)
        {
            InitializeStats(MyInfo); // Set party member stats
            yield return InitializeAttackOptions(MyInfo); // Set party member attacks
            InitializeUI(); // Set UI values
            ReadyToFight = true; // Let TurnManager know that this Actor is ready
        }
        else
        {
            Debug.Log("Could not load party member info for " + gameObject.name);
            RemoveFromFight = true; // Indicates to Turn Manager to ignore this Actor
        }
    }

    PartyStats.PartyMember LoadStatInfo()
    {
        SaveDataManager.Load(SaveType.Player); // Load stats from save data
        PartyStats.PartyMember myInfo;

        if (gameObject.name.Contains("1") && SaveDataManager.playerdata.partyStats.party.Count >= 1) // Party Member 1
            myInfo = SaveDataManager.playerdata.partyStats.party[0];
        else if (gameObject.name.Contains("2") && SaveDataManager.playerdata.partyStats.party.Count >= 2) // Party Member 2
            myInfo = SaveDataManager.playerdata.partyStats.party[1];
        else if (gameObject.name.Contains("3") && SaveDataManager.playerdata.partyStats.party.Count >= 3)// Party Member 3
            myInfo = SaveDataManager.playerdata.partyStats.party[2];
        else // No info available
            myInfo = null;
        
        return myInfo;
    }

    protected override void InitializeStats(PartyStats.PartyMember info)
    {
        if (info != null)
        {
            Name = info.Name;
            stats = info.stats;
        }
    }

    protected virtual IEnumerator InitializeAttackOptions(PartyStats.PartyMember info)
    {
        MyAbilities = new Ability[] { Skill1, Skill2, Skill3, Skill4 };
        string[] AbilityNames = { info.Skill1, info.Skill2, info.Skill3, info.Skill4 };
        for (int i = 0; i < AbilityNames.Length; i++)
        {
            string abilityName = AbilityNames[i]; // Get attack name from save file
            yield return Addressables.InstantiateAsync(abilityName, transform); // Instantiate ability prefab
            MyAbilities[i] = transform.Find(abilityName + "(Clone)").GetComponent<Ability>(); // Get reference to prefab
            aui.SetButtonInfo((AttackButtonType)i, MyAbilities[i].Name, MyAbilities[i].Cost); // put ability info into attack slot
            MyAbilities[i].User = this;
        }
        AttacksInitialized = true;
    }

    void InitializeUI()
    {
        Dim = transform.Find("Dim").GetComponent<SpriteRenderer>();
        hpBar = transform.Find("HP Slider").GetComponent<HpBar>();
        bpBar = transform.Find("BP Slider").GetComponent<HpBar>();
        NameTag = transform.Find("NameTag").GetComponent<Text>();
        NameTag.text = Name;
        hpBar.maxHealth = stats.CurrentHealth;
        hpBar.UpdateCurrentHP(stats.CurrentHealth);
        bpBar.maxHealth = 100;
        bpBar.UpdateCurrentHP(stats.Blood);
    }
    #endregion

    protected override IEnumerator TurnAction()
    {
        yield return new WaitForFixedUpdate(); // Wait a frame in case of fast start
        yield return new WaitUntil(() => AttacksInitialized == true);

        Debug.Log(Name + "'s turn!");
        List<Actor> PartyMembers = tm.PlayerList;

        stats.Blood += stats.BloodRate; // build blood
        bpBar.UpdateCurrentHP(stats.Blood);

        foreach (PlayerActor act in PartyMembers) // dim party members
            if (act != this)
                act.BecomeDim();

        aui.Open(); // Open attack menu
        bui.SlideIn(); // slide in bottom menu

    DecisionMaking: // Label for goto, in case the player cancels their attack choice

        // The attack menu opens the confirm menu and sets the description.
        // It also informs the confirm menu which attack is currently selected.
        // When the USE button is pressed, the confirm UI calls PickedAttack(attackIndex) from the current playerActor.
        yield return new WaitUntil(() => AttackChosen == true); // Wait for player to choose an attack

        if(ChosenAttack.IsSupport)
        {
            foreach (PlayerActor act in PartyMembers) // undim party members
                if (act != this)
                    act.BecomeClear();

            // Add a function that flashes the background from black to 25% gray
        }
        else
        {
            BecomeDim();
        }

        yield return new WaitUntil(() => CheckForTarget() == true || AttackChosen == false); // Wait for player to choose a target

        if (!AttackChosen)
            goto DecisionMaking;
        else
        {
            foreach (PlayerActor act in PartyMembers) // undim party members
                act.BecomeClear();
            BeginAttack();
            bui.SlideOut(); // Slide out bottom menu
            cui.SlideOut();
            yield return new WaitUntil(() => AbilityFinished == true); // Wait for ability to finish
            bpBar.UpdateCurrentHP(stats.Blood);
            ResetPickedAttack();
            EndTurn();
        }
    }

    public void PickedAttack(int MyAbilitiesIndex)
    {
        AttackChosen = true;
        ChosenAttack = GetAbilityAtIndex(MyAbilitiesIndex); // Get chosen attack from button
        aui.Close(); // Close attack menu

        // Determine party to target
        if (ChosenAttack.IsSupport)
            IsTargetingEnemies = false;
        else
            IsTargetingEnemies = true;
    }

    public void PickedHeal(Ability heal)
    {
        // Heal button finds actor from turn manager, and tells us what heal ability to use
        AttackChosen = true;
        ChosenAttack = heal;
        ChosenAttack.User = this;
        hui.Close();
        // Determine targeting scope
        if (ChosenAttack.IsSupport)
            IsTargetingEnemies = false;
        else
            IsTargetingEnemies = true;
    }

    void PickedTarget(Actor target)
    {
        TargetChosen = true;
        ChosenAttack.Target = target;
    }

    public void ResetPickedAttack()
    {
        AttackChosen = false;
        TargetChosen = false;
        AbilityFinished = false;
        ChosenAttack = null;
    }

    void BeginAttack()
    {
        ChosenAttack.Begin(); // Tell chosen attack to start
    }

    bool CheckForTarget() // 2D raycast to find an enemy
    {
        /* NOTE ABOUT PERSPECTIVE CAMERA RAYCASTING - Just use Orthographic lol
         * The mouse plane in screen to world point is at z = 0.
         * At z = 0, the camera is a point, thus the top bottom left and right edges are at 0,0
         * So for ScreenToWorldPoint, use something like Camera.main.nearClipPlane as your z argument.
         * This also requires all ray casting to be strictly 3D.
         */
        //Debug.Log("Looking for target");
        if (Input.touches.Length > 0 || Input.GetMouseButtonDown(0))
        {
            Vector2 touchPos;
            if (Input.touches.Length > 0) // Get touch screen-position
            {
                if (Input.touches[0].phase == TouchPhase.Began)
                    touchPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.touches[0].position.x, Input.touches[0].position.y, Camera.main.nearClipPlane));
                else
                    return false;
            }
            else // Get click screen-position
                touchPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane)); // for pc use

            Debug.Log("Looking for collision at " + touchPos);
            //int layerMask = LayerMask.GetMask("Actor"); // Get layermask
            RaycastHit2D hit = Physics2D.Raycast(touchPos, Vector2.zero, 100); // Raycast
            
            if (hit.collider != null)
            {
                Debug.Log("Hit " + hit.collider.gameObject.name);
                Debug.Log("Looking for enemy or player tag");
                if ((hit.collider.tag == "Enemy" && IsTargetingEnemies == true) || (hit.collider.tag == "Player" && IsTargetingEnemies == false)) // check if touch was an enemy or player
                {
                    //Debug.Log("found target");
                    Actor target = hit.collider.gameObject.GetComponent<Actor>();
                    PickedTarget(target);
                    return true;
                }
            }
        }
        return false;
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        UpdateMeters();
    }

    public void UpdateMeters() // called by abilities during attack animations
    {
        hpBar.UpdateCurrentHP(stats.CurrentHealth);
        bpBar.UpdateCurrentHP(stats.Blood);
    }

    public void BecomeClear() // fade to transparent
    {
        Dim.color = clearColor;
    }

    public void BecomeDim() // become opaque
    {
        Dim.color = dimColor;
    }

    public override IEnumerator Shake(int frames)
    {
        IsShaking = true;
        if (AnchorPosition == Vector2.zero)
            AnchorPosition = mySprite.transform.localPosition;
        do
        {
            mySprite.transform.localPosition = AnchorPosition + (Vector2.right * Random.insideUnitSphere * SHAKE_MULTIPLIER);
            frames--;
            yield return new WaitForFixedUpdate();
        } while (frames > 0);
        mySprite.transform.localPosition = AnchorPosition;
        IsShaking = false;
    }

    public override IEnumerator Shake(int frames, float multiplier)
    {
        IsShaking = true;
        if (AnchorPosition == Vector2.zero)
            AnchorPosition = mySprite.transform.localPosition;
        do
        {
            mySprite.transform.localPosition = AnchorPosition + (Vector2.right * Random.insideUnitSphere * multiplier);
            frames--;
            yield return new WaitForFixedUpdate();
        } while (frames > 0);
        mySprite.transform.localPosition = AnchorPosition;
        IsShaking = false;
    }
}
