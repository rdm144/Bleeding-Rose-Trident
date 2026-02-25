using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PartyMemberMovement : MonoBehaviour
{
    public Transform Target;
    public float TargetPositionOffset;
    public bool Wait;

    private NavMeshAgent agent;
    private Vector3 NavDestination;
    private const float RUN_SPEED = 2.5f;
    private const float ACCELERATION_RATE = 10;
    private Vector3 velocity;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = RUN_SPEED;
        agent.acceleration = ACCELERATION_RATE;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(Target != null && Wait == false)
        {
            agent.stoppingDistance = TargetPositionOffset;
            NavDestination = GetNavPosition(Target.position);
            NavDestination = Vector3.SmoothDamp(transform.position, NavDestination, ref velocity, Time.fixedDeltaTime);
            agent.SetDestination(NavDestination);
        }
        else
            agent.velocity = Vector2.zero;

        agent.isStopped = Wait;
    }

    Vector3 GetNavPosition(Vector3 position)
    {
        NavMeshHit navHit;

        if (!NavMesh.SamplePosition(position, out navHit, Mathf.Infinity, 1))
            Debug.LogError(transform.parent.name + " could not find a nav mesh position for " + position);

        return navHit.position;
    }
}
