using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Stats
{
    private int MaxHP;
    private int CurrentHP;
    private int BP;
    private int BPRate;
    private int PWR;
    private int AGI;
    private int END;

    // Getters and Setters
    public int MaxHealth {       get { return MaxHP; }     set { MaxHP =     Mathf.Clamp(value, 0, int.MaxValue); } }
    public int CurrentHealth {   get { return CurrentHP; } set { CurrentHP = Mathf.Clamp(value, 0, MaxHealth); } }
    public int Blood {           get { return BP; }        set { BP =        Mathf.Clamp(value, 0, 100); } }
    public int BloodRate {       get { return BPRate; }    set { BPRate =    Mathf.Clamp(value, 0, 100); } }
    public int Power {           get { return PWR; }       set { PWR =       Mathf.Clamp(value, 0, 100); } }
    public int Agility {         get { return AGI; }       set { AGI =       Mathf.Clamp(value, 0, 100); } }
    public int Endurance {       get { return END; }       set { END =       Mathf.Clamp(value, 0, 100); } }
    public BloodType Type { get; set; }
    public Status CurrentStatus { get; set; }
}

public class Actor : MonoBehaviour
{
    protected string _Name;
    public static TurnManager tm;
    public Stats stats;
    public bool AbilityFinished;
    public bool ReadyToFight { get; protected set; } // Used by the TurnManager to check if this actor is ready
    public bool RemoveFromFight { get; protected set; } // Lets TurnManager know to ignore this Actor
    protected Coroutine ShakeRoutine;
    protected Vector2 AnchorPosition;
    protected bool IsShaking;
    protected const int SHAKE_FRAMES = 10;
    protected const float SHAKE_MULTIPLIER = 0.1f;

    public string Name { get { return _Name; } protected set { if (value != null) _Name = value; } }
    public bool IsDead { get { return stats.CurrentHealth > 0 ? false : true; } }

    // Start is called before the first frame update
    void Start()
    {
        ReadyToFight = false;
        RemoveFromFight = false;
        StartCoroutine(InitializeInfo());
    }

    protected virtual IEnumerator InitializeInfo()
    {
        InitializeStats();
        yield return null;
    }

    // Hard-code this Actor's stats
    protected virtual void InitializeStats()
    {
        Name = "Default Actor";
        stats.MaxHealth = 500;
        stats.CurrentHealth = 500;
        stats.Agility = 100;
        stats.Blood = 50;
        stats.BloodRate = 25;
        stats.Endurance = 100;
        stats.Power = 100;
        stats.Type = BloodType.Neutral;
    }

    // Load this Actor's stats from a save file
    protected virtual void InitializeStats(PartyStats.PartyMember MyInfo)
    {
        Name = "Default Actor";
        stats.MaxHealth = 500;
        stats.CurrentHealth = 500;
        stats.Agility = 100;
        stats.Blood = 50;
        stats.BloodRate = 25;
        stats.Endurance = 100;
        stats.Power = 100;
        stats.Type = BloodType.Neutral;
    }

    public virtual void StartTurn()
    {
        StartCoroutine("TurnAction");
    }

    protected virtual IEnumerator TurnAction()
    {
        // Do some stuff
        Debug.Log(gameObject.name + "'s turn!");
        yield return new WaitForSeconds(1);
        EndTurn();
    }

    protected virtual void EndTurn()
    {
        tm.CheckWinner();
        if(!tm.GameOver)
            tm.AdvanceTurn();
    }

    public virtual void TakeDamage(int damage)
    {
        if (!IsDead)
        {
            stats.CurrentHealth -= damage; // Damage calculation occurs in Ability.cs
            //Debug.Log(Name + " took " + damage + " damage. Remaining HP: " + stats.CurrentHealth);

            if (IsDead)
            {
                //Debug.Log(Name + " has died!");
                InflictStatus(Status.Dead);
                tm.RemoveActor(this);
            }
            else if(damage > 0) // Shake when losing health, not gaining
            {
                if(damage < stats.MaxHealth / 4) // less than 1/4 dmg = regular shake
                    InitiateShake(SHAKE_FRAMES);
                else // more than 1/4 dmg = heavy shake
                    InitiateShake(SHAKE_FRAMES * 2, SHAKE_MULTIPLIER * 2);
            }
        }
        else
        {
            Debug.Log(Name + " is already dead.");
        }
    }

    public virtual void InflictStatus(Status s)
    {
        if(stats.CurrentStatus != s)
        {
            stats.CurrentStatus = s;
            Debug.Log(Name + " is now " + s + "!");
        }
    }

    protected void InitiateShake(int frameCount)
    {
        if(IsShaking)
        {
            StopCoroutine(ShakeRoutine);
            ShakeRoutine = StartCoroutine(Shake(frameCount));
        }
        ShakeRoutine = StartCoroutine(Shake(frameCount));
    }

    protected void InitiateShake(int frameCount, float multiplier)
    {
        if (IsShaking)
        {
            StopCoroutine(ShakeRoutine);
            ShakeRoutine = StartCoroutine(Shake(frameCount, multiplier));
        }
        ShakeRoutine = StartCoroutine(Shake(frameCount, multiplier));
    }

    public virtual IEnumerator Shake(int frames)
    {
        IsShaking = true;
        if (AnchorPosition == Vector2.zero)
            AnchorPosition = transform.position;
        do
        {
            transform.position = AnchorPosition + (Vector2.right * Random.insideUnitSphere * SHAKE_MULTIPLIER);
            frames--;
            yield return new WaitForFixedUpdate();
        } while (frames > 0);
        transform.position = AnchorPosition;
        IsShaking = false;
    }

    public virtual IEnumerator Shake(int frames, float multiplier)
    {
        IsShaking = true;
        if (AnchorPosition == Vector2.zero)
            AnchorPosition = transform.position;
        do
        {
            transform.position = AnchorPosition + (Vector2.right * Random.insideUnitSphere * multiplier);
            frames--;
            yield return new WaitForFixedUpdate();
        } while (frames > 0);
        transform.position = AnchorPosition;
        IsShaking = false;
    }
}

public enum BloodType { Neutral, Devil, Cyber, Solar, Cosmic, Dream } // Elemental types.

public enum Status { Normal, Poisoned, Charmed, Afraid, Dead } // Status types.