using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PlayerMovement : MonoBehaviour
{
    public GameObject virtualJoystick;
    Joystick joystick;

    private const float Y_LIMITER = 0.5f;
    private const float X_LIMITER = 0.75f;
    private const float RUN_SPEED = 2.5f;
    private const float ACCELERATION_RATE = 10;

    private Rigidbody2D rb;
    public bool IsDead;

    public float xAxis;//{ get; private set; }
    public float yAxis;// { get; private set; }

    ControlSettings.ControlType _controlType;
    NavMeshAgent agent;

    void Start()
    {
        xAxis = 0;
        yAxis = 0;
        rb = GetComponent<Rigidbody2D>();
        agent = GetComponent<NavMeshAgent>();
        agent.speed = RUN_SPEED;
        agent.acceleration = ACCELERATION_RATE;
        IsDead = false;
        joystick = virtualJoystick.GetComponent<Joystick>();
        UpdateControlType();
        MoveToSpawnPoint();
    }
    
    void Update()
    {
        if (!IsDead)
        {
            UpdateAgentEnabled();
            switch (_controlType)
            {
                case ControlSettings.ControlType.Joystick: MobileInput(); break;
                case ControlSettings.ControlType.Tap:NavMeshMovement(); break;
                default: MobileInput(); break;
            }
        }
        else
        {
            xAxis = yAxis = 0;
            if(agent.enabled == true)
            {
                agent.velocity = Vector3.zero;
                agent.SetDestination(transform.position);
                agent.isStopped = true;
            }
        }
    }

    void FixedUpdate()
    {
        switch (_controlType)
        {
            case ControlSettings.ControlType.Joystick: MobileMovement(); break;
            case ControlSettings.ControlType.Tap: break;
            default: MobileMovement(); break;
        }
    }
    
    void MoveToSpawnPoint()
    {
        SaveDataManager.Load(SaveType.Player);
        float x = SaveDataManager.playerdata.progress.respawnPointX;
        float y = SaveDataManager.playerdata.progress.respawnPointY;
        agent.enabled = false;
        transform.position = new Vector2(x, y);
        agent.enabled = true;
    }

    public void UpdateControlType()
    {
        SaveDataManager.Load(SaveType.Config);
        _controlType = SaveDataManager.configdata.controlSettings.controlType;
        UpdateAgentEnabled();
        UpdateInputUI();
    }

    void UpdateInputUI()
    {
        switch (_controlType)
        {
            case ControlSettings.ControlType.Joystick:
                virtualJoystick.GetComponent<MoveJoystick>().SlideIn();
                break;
            case ControlSettings.ControlType.Tap:
                virtualJoystick.GetComponent<MoveJoystick>().SlideOut(); // disable joystick
                break;
            default:
                virtualJoystick.GetComponent<MoveJoystick>().SlideIn(); // enable joystick
                break;
        }
    }

    #region Joystick Control
    void MobileMovement()
    {
        if (xAxis == 0 && yAxis == 0) // Check for input
            rb.linearVelocity = Vector2.zero; // Stop if no input
        else
        {
            Vector2 TargetVelocity;
            if (yAxis == 0)
                TargetVelocity = new Vector2(xAxis, yAxis).normalized * RUN_SPEED * 1.2f;
            else
                TargetVelocity = new Vector2(xAxis, yAxis).normalized * RUN_SPEED; // Get run direction and magnitude
            //TargetVelocity = new Vector2(TargetVelocity.x, TargetVelocity.y * Y_LIMITER); // Limit vert speed
            Vector2 Difference = TargetVelocity - rb.linearVelocity; // Get delta-velocity
            Vector2 Force = Difference * ACCELERATION_RATE; // Get force with acceleration
            rb.AddForce(Force, ForceMode2D.Force); // Apply force
            //rb.velocity = TargetVelocity;
        }
    }

    void MobileInput()
    {
        Joystick joystick = virtualJoystick.GetComponent<Joystick>();
        xAxis = joystick.Horizontal;
        yAxis = joystick.Vertical / 2;
    }
    #endregion

    #region NavMeshAgent Control
    void NavMeshMovement()
    {
        Vector3 touchPos = Vector3.zero;
        Vector3 ScreenPoint = Vector3.zero;
        RaycastHit2D hit;
        bool newDestination = false;

        // Get a touched / clicked position
        if (Input.GetMouseButton(0))
        {
            ScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane);
            touchPos = Camera.main.ScreenToWorldPoint(ScreenPoint); // for pc use
            newDestination = true;
        }
        else if (Input.touches.Length > 0)
        {
            foreach (Touch t in Input.touches)
            {
                //if (t.phase == TouchPhase.Began)
                //{
                    ScreenPoint = new Vector3(t.position.x, t.position.y, Camera.main.nearClipPlane);
                    touchPos = Camera.main.ScreenToWorldPoint(ScreenPoint); // for android use
                    newDestination = true;
                    break;
                //}
            }
        }

        // Find touched/clicked point on floor
        if (newDestination)
        {
            int floorMaskIndex = LayerMask.NameToLayer("Floor");
            int layerMask = 1 << floorMaskIndex;
            hit = Physics2D.Raycast(touchPos, Vector2.zero, Mathf.Infinity, layerMask, -Mathf.Infinity, Mathf.Infinity);
            //Debug.Log("Looking for collision at " + touchPos);
            if (hit.collider != null)
            {
                //Debug.Log("Looking for Floor tag");
                if (hit.collider.tag == "Floor")
                {
                    //Debug.Log("Set Destination at " + hit.point);
                    if (agent.isOnNavMesh)
                    {
                        agent.SetDestination(hit.point);
                    }
                    //else
                    //Debug.Log("Agent is not on nav mesh");
                }
            }
        }

        UpdateAgentDirection();
    }

    void UpdateAgentEnabled()
    {
        switch (_controlType)
        {
            case ControlSettings.ControlType.Joystick:
                if(agent.enabled == true)
                {
                    agent.isStopped = true;
                    agent.enabled = false;
                }
                break;
            case ControlSettings.ControlType.Tap:
                agent.enabled = true;
                agent.isStopped = false;
                break;
            default:
                if (agent.enabled == true)
                {
                    agent.isStopped = true;
                    agent.enabled = false;
                }
                break;
        }
    }

    void UpdateAgentDirection()
    {
        xAxis = agent.velocity.normalized.x;
        yAxis = agent.velocity.normalized.y;
    }
    #endregion
}