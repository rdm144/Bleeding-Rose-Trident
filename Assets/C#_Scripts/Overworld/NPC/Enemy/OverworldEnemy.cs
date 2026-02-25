using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

public class OverworldEnemy : MonoBehaviour
{
    protected static CutsceneManager cs;

#pragma warning disable 0649
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Animator Exclamation;
    [SerializeField] public GameObject[] EnemyParty;
#pragma warning restore 0649

    protected GameObject Player;

    protected Vector3 originalPosition;

    protected float WANDER_RADIUS = 3;
    protected float WANDER_TIME = 3;
    protected float WANDER_SPEED = 0.5f;
    bool wandering;
    Coroutine wanderRoutine;

    Coroutine chaseRoutine;
    bool chasing;
    public float CHASE_RADIUS = 1.5f;
    protected float DETECT_RADIUS = 1f;
    protected float CHASE_SPEED = 2;

    Coroutine returnRoutine;

    // Start is called before the first frame update
    void Start()
    {
        Exclamation.enabled = false;
        Exclamation.gameObject.GetComponent<SpriteRenderer>().sprite = null;
        cs = GameObject.FindGameObjectWithTag("CutsceneCanvas").GetComponent<CutsceneManager>();
        Player = GameObject.FindGameObjectWithTag("Player");
        originalPosition = GetNavPosition(transform.position);

        wanderRoutine = StartCoroutine(Wander());
    }

    private void FixedUpdate()
    {
        if(!chasing)
        {
            if (Mathf.Abs((Player.transform.position - transform.position).magnitude) <= DETECT_RADIUS)
            {
                if(wanderRoutine != null)
                    StopCoroutine(wanderRoutine);
                if (returnRoutine != null)
                    StopCoroutine(returnRoutine);
                chaseRoutine = StartCoroutine(Chase());
            }
        }
    }

    protected virtual Vector3 GetNavPosition(Vector3 position)
    {
        NavMeshHit navHit;

        if (!NavMesh.SamplePosition(position, out navHit, WANDER_RADIUS, 1))
            Debug.LogError(transform.parent.name + " could not find a nav mesh position for " + position);

        return navHit.position;
    }

    // Transition to battle if Player collides with this.
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.parent.tag == "Player")
        {
            // Reset AI
            wandering = false;
            if (wanderRoutine != null)
                StopCoroutine(wanderRoutine);
            if (returnRoutine != null)
                StopCoroutine(returnRoutine);
            if (chaseRoutine != null)
                StopCoroutine(chaseRoutine);
            agent.isStopped = true;
            agent.ResetPath();
            agent.velocity = Vector3.zero;

            if (Player.GetComponent<PlayerMovement>().IsDead == false)
            {
                Player.GetComponent<PlayerMovement>().IsDead = true;
                StartCoroutine(TransitionToBattle());
            }
            else
                returnRoutine = StartCoroutine(ReturnToOrigin());
        }
    }

    // Controls the visual effects for transitioning to a battle
    protected virtual IEnumerator TransitionToBattle()
    {
        AlertEnemyTracker(); // Tell enemy tracker to save this enemy's child-id to the save file

        transform.parent.SetParent(null); // remove enemy from enemytracker object
        DontDestroyOnLoad(transform.parent); // keep enemy when loading into battle mode

        cs.SetScreenFadeColor(new Color(1, 1, 1, 0)); // set screenfade to transparent white
        AsyncOperation op = SceneManager.LoadSceneAsync("Battle", LoadSceneMode.Single); // begin async loading battle

        SaveDataManager.Load(SaveType.Player); // Save respawn point
        SaveDataManager.playerdata.progress.respawnPointX = Player.transform.position.x;
        SaveDataManager.playerdata.progress.respawnPointY = Player.transform.position.y;
        SaveDataManager.Save(SaveType.Player);
        //Debug.Log("Respawn Position saved as: " + Player.transform.position.x + ", " + Player.transform.position.y);

        op.allowSceneActivation = false; // prevent immediate scene switch
        yield return cs.FadeOpaque(cs.ScreenFade, 0.5f); // fade to white

        yield return new WaitUntil(() => op.progress == 0.9f); // wait for battle to load
        op.allowSceneActivation = true;
    }

    protected virtual void AlertEnemyTracker()
    {
        transform.root.GetComponent<EnemyTracker>().PreparingToBattle(this);
    }

    protected virtual IEnumerator Wander()
    {
        wandering = true;
        chasing = false;
        agent.speed = WANDER_SPEED;
        while(wandering)
        {
            yield return new WaitForSeconds(WANDER_TIME);
            Vector3 randomDirection = Random.insideUnitSphere * WANDER_RADIUS;
            randomDirection += originalPosition; //transform.position;

            Vector3 navDestination = GetNavPosition(randomDirection);
            agent.SetDestination(navDestination);

            yield return new WaitForFixedUpdate();
        }
    }

    protected virtual IEnumerator Chase()
    {
        chasing = true;
        wandering = false;
        agent.isStopped = true;
        agent.velocity = Vector2.zero;
        agent.speed = CHASE_SPEED;

        Exclamation.enabled = true; // play exclamation mark animation
        Exclamation.Play("Exclamation_Mark", 0, 0);
        yield return new WaitForSeconds(Exclamation.GetCurrentAnimatorClipInfo(0)[0].clip.averageDuration / 2);
        Exclamation.enabled = false;
        Exclamation.gameObject.GetComponent<SpriteRenderer>().sprite = null;

        agent.isStopped = false; // move towards the player
        do
        {
            Vector3 playerNavLocation = GetNavPosition(Player.transform.position);
            agent.SetDestination(playerNavLocation);
            yield return new WaitForFixedUpdate();
        } while (Mathf.Abs((Player.transform.position - transform.position).magnitude) <= CHASE_RADIUS);

        yield return new WaitForSeconds(WANDER_TIME); // pause

        chasing = false; // return to starting position
        returnRoutine = StartCoroutine(ReturnToOrigin());
        yield return new WaitForFixedUpdate();
    }

    protected virtual IEnumerator ReturnToOrigin()
    {
        agent.speed = WANDER_SPEED;
        agent.SetDestination(originalPosition);
        yield return new WaitUntil(() => transform.position == originalPosition);
        wanderRoutine = StartCoroutine(Wander());
        yield return null;
    }

    public void Deactivate() // called from enemy tracker
    {
        transform.parent.gameObject.SetActive(false);
    }
}
