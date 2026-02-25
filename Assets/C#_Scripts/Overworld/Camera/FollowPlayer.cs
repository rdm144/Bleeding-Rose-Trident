using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FollowPlayer : MonoBehaviour
{
    GameObject Player;
    Rigidbody2D rb;
    Vector3 Z_Offset;
    Vector3 velocity = Vector3.zero;
    const float LEAD_MULTIPLIER = 1;
    const float LERP_MAGNITUDE = 6;//0.2f;
    float speed = 300;
    public enum FollowType { Simple, Lerp, LerpLead };
    public FollowType followtype;

    // Start is called before the first frame update
    void Start() {
        Player = GameObject.FindGameObjectWithTag("Player");
        Z_Offset = new Vector3(0, -0.5f, -10);
        rb = GetComponent<Rigidbody2D>();
        transform.position = Player.transform.position + Z_Offset;
        followtype = FollowType.LerpLead;
    }

    void LateUpdate() {
        if(followtype == FollowType.Simple)
            SimpleFollow();
        //SmoothFollow();
        //SmoothLead();
        if (followtype == FollowType.Lerp)
            PhysicsFollow();
    }

    private void FixedUpdate()
    {
        //PhysicsFollow();
        if(followtype == FollowType.LerpLead)
            PhysicsLead();
    }

    void SimpleFollow() {
        transform.position = Player.transform.position + Z_Offset;
    }

    void SmoothFollow() {
        Vector3 target = Vector3.Lerp(transform.position, Player.transform.position + Z_Offset, Time.deltaTime * LERP_MAGNITUDE);
        //rb.MovePosition(target);
        transform.position = target;
    }

    void SmoothLead() {
        float direction = Mathf.Clamp(Player.GetComponent<Rigidbody2D>().linearVelocity.x, -1, 1);
        Vector3 target = Player.transform.position + Z_Offset + direction * Vector3.right * LEAD_MULTIPLIER;
        transform.position = Vector3.Lerp(transform.position, target, LERP_MAGNITUDE);
    }

    void PhysicsFollow() {
        Vector3 direction = Player.transform.position + Z_Offset - transform.position;
        rb.linearVelocity = (direction * Time.fixedDeltaTime * speed);
        //Vector3 target = Vector3.Lerp(transform.position, Player.transform.position + Z_Offset, Time.deltaTime * LERP_MAGNITUDE);
        //rb.MovePosition(target);
    }

    void PhysicsLead()
    {
        Vector3 direction = Player.transform.position + Z_Offset - transform.position;

        Vector3 vel = Player.GetComponent<Rigidbody2D>().linearVelocity * new Vector3(0.5f, 0.25f, 0);
        if (Player.GetComponent<NavMeshAgent>() != null)
            if(Player.GetComponent<NavMeshAgent>().enabled == true)
                vel = (Vector2)Player.GetComponent<NavMeshAgent>().velocity * new Vector3(0.5f, 0.25f, 0);
            
        rb.linearVelocity = ((direction + vel) * Time.fixedDeltaTime * speed / 2);
        //Vector3 target = Vector3.Lerp(transform.position, Player.transform.position + Z_Offset, Time.deltaTime * LERP_MAGNITUDE);
        //rb.MovePosition(target);
    }

    public void CameraShake()
    {
        // Camera constantly oversteps the target, thus shaking wildly
        Vector3 velocity = (Player.transform.position + Z_Offset - transform.position).normalized * LERP_MAGNITUDE * Time.fixedDeltaTime;
        rb.MovePosition(transform.position + velocity);
    }
}