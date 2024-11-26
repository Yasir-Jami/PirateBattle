using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BoatFSM : FSM
{
     public enum FSMState {
        None,
        Entry,
        Patrol,
        Chase,
        Attack,
        Dead,
    }

    //Current state that the NPC is reaching
    public FSMState curState = FSMState.None;

    //Speed of the boat
    private float curSpeed = 60.0f;

    //Boat Rotation Speed
    private float curRotSpeed = 2.0f;

    //Cannonball
    public GameObject CannonBall;
    public Transform LeftCannonPoint;
    public Transform RightCannonPoint;
    public float shotForce = 300.0f;

    private float cooldown = 5.0f;
    private float curCooldown;
    private bool firedRecently = false;
    private bool isShooting = false;

    //Whether the NPC is destroyed or not
    private bool bDead = false;
    private int health = 99;

    // We overwrite the deprecated built-in `rigidbody` variable.
    new private Rigidbody rigidbody;

    //Player Transform
    private Transform playerTransform;
    private GameObject[] PlayerList;

    //Next destination position of the NPC Tank
    private Vector3 destPos;
    private Vector3 entryPos;

    //List of points for patrolling, spawning
    private GameObject[] pointList;
    private GameObject[] entryList;

    //Cannonball shooting rate
    public float shootRate = 5.0f;
    public float elapsedTime = 0.0f;

    // Patrolling Radius
    public float patrollingRadius = 100.0f;
    public float attackRadius = 200.0f;
    public float playerNearRadius = 300.0f;

    private NavMeshAgent navAgent;

    //Sets the state of the object to None
    public void SetNone() {
        curState = FSMState.None;
    }

    //Sets the state of the object to Patrol
    public void SetPatrol() {
       curState = FSMState.Patrol;
    }

    //Sets the state of the object to Entry
    public void SetEntry() {
        curState = FSMState.Entry;
    }


    //Initialize the Finite state machine for the NPC tank
    protected override void Initialize() {

        //Get the list of patrol points
        pointList = GameObject.FindGameObjectsWithTag("PatrolPoint");

        //Get the list of entry points
        entryList = GameObject.FindGameObjectsWithTag("EntryPoint");

        //Get the list of players
        PlayerList = GameObject.FindGameObjectsWithTag("Player");

        navAgent = GetComponent<NavMeshAgent>();

        //Sets patrol and entry points
        FindNextPoint();
        FindClosestEntryPoint();

        //Debug.Log("Entry Pos: " + entryPos);

        curCooldown = cooldown;

        //Get the target enemy(Player)
        if (PlayerList.Length == 0) {
            playerTransform = null;
        }
        else {
            GameObject objPlayer = PlayerList[0];
            playerTransform = objPlayer.transform;
        }

        // Get the rigidbody
        rigidbody = GetComponent<Rigidbody>();

         if (!playerTransform)
            print("Player doesn't exist. Please add one with Tag named 'Player'");

    }

    //Update each frame
    protected override void FSMUpdate() {
        switch (curState) {
            case FSMState.Entry:
                UpdateEntryState();
                break;
            case FSMState.Patrol:
                UpdatePatrolState();
                break;
            case FSMState.Chase:
                UpdateChaseState();
                break;
            case FSMState.Attack:
                UpdateAttackState();
                break;
            case FSMState.Dead:
                UpdateDeadState();
                break;
        }

        //Get the list of players
        PlayerList = GameObject.FindGameObjectsWithTag("Player");
        if (PlayerList.Length == 0)
        {
            curState = FSMState.None;
        }

        //Go to dead state is no health left
        if (health <= 0)
            curState = FSMState.Dead;
    }

    /// Entry State
    protected void UpdateEntryState() {

        //Debug.Log(Vector3.Distance(transform.position, entryPos));

        //Check if point is reached
        if (Vector3.Distance(transform.position, entryPos) <= 20) {
            curState = FSMState.Patrol;
        }

        //Rotate to the target point
        Quaternion targetRotation = Quaternion.LookRotation(entryPos - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * curRotSpeed);

        //Go Forward
        transform.Translate(Vector3.forward * Time.deltaTime * curSpeed);

    }

    /// Patrol state
    protected void UpdatePatrolState() {

        Debug.Log("NavAgent: " + navAgent);
        navAgent.destination = destPos;

        //Find another random patrol point if the current point is reached
         if (Vector3.Distance(transform.position, destPos) <= patrollingRadius) {
            print("Reached the destination point\ncalculating the next point");
            FindNextPoint();
        }

        for (int p = 0;p < PlayerList.Length;p++)
        {
            if (PlayerList[p] != null)
            {
                Transform targetTransform = PlayerList[p].transform;
                if (Vector3.Distance(transform.position, targetTransform.position) <= playerNearRadius) {
                    print("Switch to Chase Position");
                    //playerTransform.position = targetTransform.position;
                    curState = FSMState.Chase;
                }
            }
        }

        //Check the distance with player ship
        //When the distance is near, transition to chase state
        //else if (Vector3.Distance(transform.position, playerTransform.position) <= playerNearRadius) {
        //    print("Switch to Chase Position");
        //    curState = FSMState.Chase;
        //}

        //Rotate to the target point
        //Quaternion targetRotation = Quaternion.LookRotation(destPos - transform.position);
        //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * curRotSpeed);

        //Go Forward
        //transform.Translate(Vector3.forward * Time.deltaTime * curSpeed);

        //Initiate interval firing
        if (!isShooting)
        {
            InvokeRepeating("FireCannons", 3f, shootRate);
            isShooting = true;
        }

    }

    /// Chase state
    protected void UpdateChaseState() {
        if (isShooting) {
            DisableFiring();
        }

        //Set the target position as the player position
        destPos = playerTransform.position;

        //Check the distance with player boat
        //When the distance is near, transition to attack state
        float dist = Vector3.Distance(transform.position, playerTransform.position);
        if (dist <= attackRadius) {
            curState = FSMState.Attack;
        }
        //Go back to patrol if player gets too far
        else if (dist >= playerNearRadius) {
            curState = FSMState.Patrol;
        }

        //Go Forward
        //transform.Translate(Vector3.forward * Time.deltaTime * curSpeed);
    }

    /// Attack state
    protected void UpdateAttackState() {
        //Set the target position as the player position
        if (playerTransform == null) {
            SetNone();
        }
        else {
            destPos = playerTransform.position;
        
            Vector3 frontVector = Vector3.forward;

            //Check the distance with the player boat
            float dist = Vector3.Distance(transform.position, playerTransform.position);
            if (dist >= attackRadius && dist < playerNearRadius) {
                // Rotate target point
                // The rotation is only around the vertical axis of the boat.
                Quaternion targetRotation = Quaternion.FromToRotation(frontVector, destPos - transform.position);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * curRotSpeed);

                //Go Forward
                transform.Translate(Vector3.forward * Time.deltaTime * curSpeed);

                curState = FSMState.Attack;
            }
            //Transition to patrol if the boat gets too far
            else if (dist >= playerNearRadius) {
                curState = FSMState.Patrol;
            }
        }
    }

    /// Dead state
    protected void UpdateDeadState() {
        //Show the dead animation with some physics effects
        if (!bDead) {
            bDead = true;
        }
    }

    private void DisableFiring()
    {
        CancelInvoke("FireCannons");
        isShooting = false;
    }

    /// Shoot the Cannonballs from the Cannons
    private void FireCannons() {
        //Spawn cannonballs
        GameObject rightCannonball = Instantiate(CannonBall, RightCannonPoint.transform.position, Quaternion.identity) as GameObject;
        GameObject leftCannonball = Instantiate(CannonBall, LeftCannonPoint.transform.position, Quaternion.identity) as GameObject;

        // Shoot cannonballs
        rightCannonball.GetComponent<Rigidbody>().velocity = transform.right * -shotForce;
        leftCannonball.GetComponent<Rigidbody>().velocity = transform.right * shotForce;

        // Destroy cannonballs after x seconds
        Destroy(rightCannonball, 1f);
        Destroy(leftCannonball, 1f);
    }

    /// Check the collision with the bullet
    /// <param name="collision"></param>
    void OnCollisionEnter(Collision collision) {
        //Reduce health
        if (collision.gameObject.tag == "Bullet")
            //health -= collision.gameObject.GetComponent<Cannonball>().damage;
            health -= 33;
    }

    /// Find the next semi-random patrol point
    protected void FindNextPoint() {
        print("Finding next point");
        int rndIndex = Random.Range(0, pointList.Length);
        float rndRadius = 10.0f;

        Vector3 rndPosition = Vector3.zero;
        destPos = pointList[rndIndex].transform.position + rndPosition;

        //Check Range
        //Prevent to decide the random point as the same as before
        if (IsInCurrentRange(destPos)) {
            rndPosition = new Vector3(Random.Range(-rndRadius, rndRadius), 0.0f, Random.Range(-rndRadius, rndRadius));
            destPos = pointList[rndIndex].transform.position + rndPosition;
        }

    }

    protected void FindClosestEntryPoint() {
        float closest = 0;
        for (int p = 0;p < entryList.Length;p++) {
            //Debug.Log(p);
            //Debug.Log(entryList.Length);
            if (p == 0) {
                entryPos = entryList[p].transform.position;
                closest = Vector3.Distance(transform.position, entryList[p].transform.position); 
            }
            float dist = Vector3.Distance(transform.position, entryList[p].transform.position);
            if (dist <= closest) {
                entryPos = entryList[p].transform.position;
                closest = dist;
            }
            Debug.Log("Distance: " + dist);
        }
    }

    /// Check whether the next random position is the same as current tank position
    /// <param name="pos">position to check</param>
    protected bool IsInCurrentRange(Vector3 pos) {
        float xPos = Mathf.Abs(pos.x - transform.position.x);
        float zPos = Mathf.Abs(pos.z - transform.position.z);

        if (xPos <= 50f && zPos <= 50f)
            return true;

        return false;
    }

    protected void checkPlayers()
    {
        for (int p = 0;p < PlayerList.Length;p++)
        {
            Transform targetTransform = PlayerList[p].transform;
        }
    }

    public void Activate()
    {
        Initialize();
    }

}
