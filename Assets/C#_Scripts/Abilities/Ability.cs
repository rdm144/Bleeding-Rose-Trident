using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public enum AttackRank { None, Weak, Strong, Fierce, Hyper, Ultimate }

public class Ability : MonoBehaviour // to hold screen effects, play animations, and shake camera
{
    protected GameObject DamageCanvas;

    // Accessors and Mutators
    // For some unknown reason the get and set functions caused stack overflow exceptions despite never looping :/
    public string Name;// {     get { return Name; }    set { if (value != null) Name = value; } }
    public Actor User;// {      get { return User; }    set { if (value != null) User = value; } }
    public Actor Target;// {    get { return Target; }  set { if (value != null) Target = value; } }
    public Actor[] Targets;// { get { return Targets; } set { if (value != null) Targets = value; } }
    public int Cost;// {        get { return Cost; }    set { Cost = Mathf.Clamp(value, 0, 100); } }
    public BloodType Type;// {  get; protected set; }
    public AttackRank Rank;
    public string Description;
    // Do we aim at the User's party or the Enemy's party?
    public bool IsSupport;// {  get; protected set; }

    void Start()
    {
        Name = "Default Ability";
        Cost = 100;
        Type = BloodType.Dream;
        Rank = AttackRank.Ultimate;
        Description = "Ultimate Dream damage to all enemies. May cause instant Death.";
        IsSupport = false;
    }

    public void Begin()
    {
        StartCoroutine("Play");
    }
    
    public virtual IEnumerator Play() { yield return null; }

    // Compare user's AGL to target's PWR
    protected bool AttackMissed()
    {
        int rand = Random.Range(0, Target.stats.Power);
        if (rand <= User.stats.Agility)
            return false;
        else
            return true;
    }

    // Compare user's AGL to target's AGL
    protected bool IsCritical()
    {
        int rand = Random.Range(0, Target.stats.Agility);
        if (rand <= User.stats.Agility)
            return false;
        else
            return true;
    }

    // Get base damage based on the attack's rank
    protected int GetBaseDamage()
    {
        int R = (int)Rank;
        int BaseDamage = (int)(10 * Mathf.Pow(R, 2) + 30 * R); // B = R(40 + 10(R - 1)) = 10R^2 + 30R
        // 40, 100, 180, 280, 400
        return BaseDamage;
    }

    /// <summary>
    /// Calculates damage using skill base damage, user's power, user's blood, and target's endurance.
    /// </summary>
    /// <param name="baseDamage">The Ability's base damage.</param>
    /// <param name="UserPWR">The User's Power stat.</param>
    /// <param name="UserBLD">The User's Blood stat.</param>
    /// <param name="TargetEND">The Target's Endurance stat.</param>
    /// <returns>Calulated damage</returns>
    protected int CalculateDamage(int UserPWR, int UserBLD, int TargetEND)
    {
        int BaseDamage = GetBaseDamage();
        int Damage = BaseDamage * (int)Mathf.Pow((UserPWR / TargetEND), 1); // D = B(P/E)^2
        if(IsCritical())
            Damage = (int)(1.5 * (Damage + BaseDamage * (int)Mathf.Pow((UserPWR / 2), 2))); // D = 1.5(D + B(P/2)^2)
        
        return Damage;
    }

    protected IEnumerator InitializeDamageCanvas()
    {
        string canvasname = "DamageCanvas"; // Get attack name from save file
        yield return Addressables.InstantiateAsync(canvasname, transform); // Instantiate attack prefab
        DamageCanvas = transform.Find(canvasname + "(Clone)").gameObject; // Get reference to prefab
    }

    protected virtual IEnumerator DisplayText(string text)
    {
        if (DamageCanvas == null)
            yield return InitializeDamageCanvas();
        GameObject dmg = Instantiate(DamageCanvas, Target.transform.position, Quaternion.identity);
        dmg.GetComponent<DamageText>().SetText(text);
    }

    protected virtual IEnumerator DisplayText(float textNumber)
    {
        if (DamageCanvas == null)
            yield return InitializeDamageCanvas();
        GameObject dmg = Instantiate(DamageCanvas, Target.transform.position, Quaternion.identity);
        dmg.GetComponent<DamageText>().SetText(textNumber.ToString());
    }

    protected virtual IEnumerator DisplayText(string text, Actor CustomTarget)
    {
        if (DamageCanvas == null)
            yield return InitializeDamageCanvas();
        GameObject dmg = Instantiate(DamageCanvas, CustomTarget.transform.position, Quaternion.identity);
        dmg.GetComponent<DamageText>().SetText(text);
    }

    protected virtual IEnumerator DisplayText(float textNumber, Actor CustomTarget)
    {
        if (DamageCanvas == null)
            yield return InitializeDamageCanvas();
        GameObject dmg = Instantiate(DamageCanvas, CustomTarget.transform.position, Quaternion.identity);
        dmg.GetComponent<DamageText>().SetText(textNumber.ToString());
    }

    // Compare ability type to Target type. Solar > Devil. Devil > Cyber. Cyber > Solar. Cosmic <-> Dream.
    protected bool CompareTypes(BloodType AttackType, BloodType TargetType)
    {
        switch(AttackType)
        {
            case BloodType.Neutral: return false; // Neutral is not strong against anything.
            case BloodType.Devil: return TargetType == BloodType.Cyber ? true : false; // Devil beats Cyber
            case BloodType.Cyber: return TargetType == BloodType.Solar ? true : false; // Cyber beats Solar
            case BloodType.Solar: return TargetType == BloodType.Devil ? true : false; // Solar beats Devil
            case BloodType.Cosmic: return TargetType == BloodType.Dream ? true : false; // Cosmic beats Dream
            case BloodType.Dream: return TargetType == BloodType.Cosmic ? true : false; // Dream beats Cosmic
            default: return false;
        }
    }
}