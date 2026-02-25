using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

/*  A NOTE ON HOW THIS WORKS
 *  1. TurnManager sets up turn order and press-turn count.
 *  2. TurnManager tells an actor to begin their turn.
 *  3. Actor runs and finishes their TurnAction logic.
 *  4. Actor tells TurnManager to start the next turn.
 *  5. Repeat step 2.
 */
public class ActorSort : IComparer<Actor>
{
    public int Compare(Actor x, Actor y)
    {
        return x.name.CompareTo(y.name);
    }
}

public class TurnManager : MonoBehaviour
{
    public List<Actor> ActorList;
    public List<Actor> PlayerList;
    public List<Actor> EnemyList;
    public PressTurnUI ptui;
    public BottomUI bui;
    public ResultsUI rui;
    public GameObject DefaultEnemy;
    public int turnIndex;
    public int PressTurns;
    public bool PlayerTurn;
    bool FinishedSlidingPlayers;
    public bool GameOver { get; private set; }

    public PlayerActor CurrentPlayerActor { get { return PlayerList[turnIndex].GetComponent<PlayerActor>(); } } // What if all players are dead?

    // Start is called before the first frame update
    void Start()
    {
        GameOver = false;
        Actor.tm = this;
        PlayerTurn = true;
        FinishedSlidingPlayers = false;
        turnIndex = 0;
        StartCoroutine(PrepareToStart()); // Slide in -> Calc press turns -> display banner -> Battle Start
    }

    // Update is called once per frame
    void Update() {}

    void InitializeLists()
    {
        ActorSort a = new ActorSort();

        PlayerList = new List<Actor>(); // Get all player actors
        foreach (GameObject g in GameObject.FindGameObjectsWithTag("Player"))
            PlayerList.Add(g.GetComponent<Actor>());
        PlayerList.Sort(a);

        EnemyList = new List<Actor>(); // Get all enemy actors
        foreach (GameObject g in GameObject.FindGameObjectsWithTag("Enemy"))
            EnemyList.Add(g.GetComponent<Actor>());

        ActorList = new List<Actor>(); // Get all actors
        ActorList = PlayerList.Concat(EnemyList).ToList();
    }

    void BattleStart()
    {
        if (PlayerTurn)
            PlayerList[turnIndex].StartTurn();
        else
            EnemyList[turnIndex].StartTurn();
    }

    IEnumerator PrepareToStart()
    {
        SpawnEnemyParty();                                      // Instantiate the enemy party
        InitializeLists();                                      // Record all Actors on the field
        yield return WaitForActorReady();                       // Wait until all Actors are ready
        yield return new WaitForSeconds(0.25f);                 // Delay sliding in player cards for a bit
        for (int i = 0; i < PlayerList.Count; i++)              // Slide in player cards from offscreen
            StartCoroutine(SlideInPlayers(i));
        yield return new WaitUntil(() => FinishedSlidingPlayers == true); // Wait until atleast one player card has finished sliding
        CalculatePressTurnCount();                              // Calculate press turns for the starting party
        ptui.DisplayBanner(PlayerTurn);                         // Show the starting party's turn banner
        yield return new WaitForSeconds(0.75f);                 // Wait a bit before beginning fight
        BattleStart();                                          // HEAVEN OR HELL, DUEL 1, LET'S ROCK!!!
    }

    void SpawnEnemyParty()
    {
        GameObject overworldEnemy = GameObject.FindGameObjectWithTag("OverworldEnemy"); // Get the overworld enemy
        if (overworldEnemy != null)
        {
            OverworldEnemy owe = overworldEnemy.GetComponentInChildren<OverworldEnemy>(); // get the OverworldEnemy component
            if (owe != null) // Check if overworldEnemy component isn't null
            {
                Transform canvas = GameObject.Find("BattleCanvas").GetComponent<Transform>(); // Get the battle canvas' transform
                GameObject[] enemyParty = owe.EnemyParty; // Get the enemy party
                foreach (GameObject enemy in enemyParty)
                    Instantiate(enemy, canvas); // instantiate the enemy, and place within the battle canvas
            }
            else
                Debug.LogError("Could not find the OverworldEnemy component within the overworld enemy's children!");
            Destroy(overworldEnemy);
        }
        else
        {
            Debug.Log("Unable to find an object tagged as OverworldEnemy; Activating the default enemy instead.");
            if (DefaultEnemy != null)
                DefaultEnemy.SetActive(true);
            else
                Debug.LogError("Could not activate Default Enemy, for it is null!");
        }
            
    }

    void CalculatePressTurnCount()
    {
        ptui.RemoveTurns(ptui.GetCurrentPressTurnCount());

        if (PlayerTurn)
        {
            ptui.SetTurnTag("PLAYER");
            PressTurns = PlayerList.Count; // 3
        }
        else
        {
            ptui.SetTurnTag("ENEMY");
            PressTurns = EnemyList.Count * 4; // 3
        }
            
        ptui.AddTurns(PressTurns);
    }

    public void AdvanceTurn()
    {
        PressTurns--; // Reduce press turn count
        ptui.RemoveTurns(1); // Update press turn UI

        if(PressTurns > 0) // check if press turns remain
        {
            turnIndex++; // Advance down actor list
            if (PlayerTurn)
            {
                if (turnIndex >= PlayerList.Count)
                    turnIndex = 0;
                PlayerList[turnIndex].StartTurn();
            }
            else
            {
                if (turnIndex >= EnemyList.Count)
                    turnIndex = 0;
                EnemyList[turnIndex].StartTurn();
            }
        }
        else // No more press turns
        {
            PlayerTurn = !PlayerTurn;
            turnIndex = 0;
            CalculatePressTurnCount();
            ptui.DisplayBanner(PlayerTurn);
            if (PlayerTurn)
            {
                bui.SlideIn();
                PlayerList[turnIndex].StartTurn();
            }
            else
            {
                bui.SlideOut();
                EnemyList[turnIndex].StartTurn();
            }
        }
    }

    IEnumerator WaitForActorReady()
    {
        foreach (Actor a in ActorList)
        {
            while (a.ReadyToFight == false && a.RemoveFromFight == false)
            {
                yield return new WaitForFixedUpdate(); // Wait for actor to get ready
            }
        }

        yield return new WaitForFixedUpdate();

        int index = 0;
        int maxIndex = ActorList.Count;

        while(index < maxIndex)
        {
            Actor a = ActorList[index];
            if (a.RemoveFromFight == true)
            {
                Debug.Log("Removing " + a.name + " from all lists");
                RemoveActor(a); // Remove actor from Player/Enemy list
                if (ActorList.Contains(a)) // Remove actor from Actor list
                    ActorList.Remove(a);
                maxIndex = ActorList.Count;
            }
            else
                index++;
        }
    }

    IEnumerator SlideInPlayers(int MemberNumber)
    {
        float[] LocX = { -240, 0, 240 }; // 720 / 3 = 240
        float lerpspeed = 10;
        Actor player = PlayerList[MemberNumber];
        RectTransform rekt = player.GetComponent<RectTransform>();
        Vector3 target = new Vector3(LocX[MemberNumber], rekt.localPosition.y, rekt.localPosition.z);
        yield return new WaitForSeconds(0.1f * MemberNumber);
        while (rekt.localPosition.x > target.x + 0.5f)
        {
            rekt.localPosition = Vector3.Lerp(rekt.localPosition, target, lerpspeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        rekt.localPosition = target;
        FinishedSlidingPlayers = true;
    }

    public void RemoveActor(Actor deadActor)
    {
        if (EnemyList.Contains(deadActor)) // if enemy, remove from enemy list
            EnemyList.Remove(deadActor);
        else if (PlayerList.Contains(deadActor)) // if player, remove from player list. Worst case O(nPlayers + nEnemies).
            PlayerList.Remove(deadActor);
        else
            Debug.LogError("Could not remove " + deadActor.Name + " from turn manager.");

        // DO NOT remove from actor list
        //if (PlayerList.Count > 0 && EnemyList.Count > 0) // if both teams are still active, recalculate press turns
            //CalculatePressTurnCount();
    }

    public void CheckWinner()
    {
        if (PlayerList.Count > 0 && EnemyList.Count == 0) // Win
        {
            GameOver = true;
            Debug.Log("Player Wins!");
            rui.SlideIn();
        }
        else if(PlayerList.Count == 0) // Lose
        {
            GameOver = true;
            Debug.Log("Player Loses.");
            SceneManager.LoadScene("Title");
        }
        // or neither
    }
}