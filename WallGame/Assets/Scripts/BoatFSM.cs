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
        Ram,
        Idle,
        Dead,
    }

    //Current state that the NPC is reaching
    public FSMState curState = FSMState.None;

    //Cannonball
    public GameObject CannonBall;
    public Transform LeftCannonPoint;
    public Transform RightCannonPoint;
    public float shotForce = 100.0f;

    //Shooting Values
    private float cooldown = 5.0f;
    private float curCooldown;
    private bool isShooting = false;

    //Whether the NPC is destroyed or not
    private bool bDead = false;
    private int health = 3;

    //Player Transform
    private Transform playerTransform;
    private GameObject[] PlayerList;

    //Next destination position of the NPC Boat
    private Vector3 playerPos;
    private Vector3 patrolPos;
    private Vector3 entryPos;

    //List of points for patrolling, spawning
    private GameObject[] pointList;
    private GameObject[] entryList;

    //Cannonball shooting rate
    public float shootRate = 5.0f;

    // Patrolling Radius
    public float patrollingRadius = 20.0f;
    public float RamRadius = 150.0f;

    private NavMeshAgent navAgent;
    [SerializeField] int boatSpeed;

    public int startDelayTime = 5;
    public int delayTime = 0;
    public bool isDelay = false;

    //Sets the state of the object to None
    public void SetNone() {
        curState = FSMState.None;
        navAgent.speed = 0;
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
            case FSMState.Ram:
                UpdateRamState();
                break;
            case FSMState.Idle:
                UpdateIdleState();
                break;
            case FSMState.Dead:
                UpdateDeadState();
                break;
        }

        //Get the list of players
        PlayerList = GameObject.FindGameObjectsWithTag("Player");
        if (PlayerList.Length == 0 || playerTransform == null)
        {
            curState = FSMState.None;
            navAgent.speed = 0;
        }

        //Go to dead state is no health left
        if (health <= 0)
            curState = FSMState.Dead;
    }

    /// Entry State
    protected void UpdateEntryState() {

        //Debug.Log(Vector3.Distance(transform.position, entryPos));

        navAgent.destination = entryPos;
        navAgent.speed = boatSpeed;

        //Check if point is reached
        if (Vector3.Distance(transform.position, entryPos) <= 20) {
            curState = FSMState.Patrol;
        }

    }

    /// Patrol state
    protected void UpdatePatrolState() {

        //Debug.Log("NavAgent: " + navAgent);
        navAgent.destination = patrolPos;
        navAgent.speed = boatSpeed;

        //Find another random patrol point if the current point is reached
         if (Vector3.Distance(transform.position, patrolPos) <= patrollingRadius) {
            print("Reached the destination point\ncalculating the next point");
            FindNextPoint();
        }

        for (int p = 0;p < PlayerList.Length;p++)
        {
            if (PlayerList[p] != null)
            {
                Transform targetTransform = PlayerList[p].transform;
                //Debug.Log("Target: " + targetTransform.position);
                if (Vector3.Distance(transform.position, targetTransform.position) <= RamRadius) {
                    print("Switch to Ram Position");
                    //Time.timeScale = 0;
                    //playerTransform.position = targetTransform.position;
                    curState = FSMState.Ram;
                }
            }
        }

        //Initiate interval firing if not doing so already
        if (!isShooting)
        {
            InvokeRepeating("FireCannons", 3f, shootRate);
            isShooting = true;
        }

    }

    /// Chase state
    protected void UpdateRamState() {
        if (isShooting) {
            DisableFiring();
        }

        if (playerTransform == null)
        {
            curState = FSMState.Patrol;
        }
        else {
            //Set the target position as the player position
            playerPos = playerTransform.position;
            navAgent.destination = playerPos;
        }

        //Check the distance with player boat
        float dist = Vector3.Distance(transform.position, playerTransform.position);

        //Go back to patrol if player gets too far
        if (dist > RamRadius) {
            curState = FSMState.Patrol;
        }
    }

    protected void UpdateIdleState() {
        navAgent.speed = 0;
        if (delayTime <= 0 && isDelay == false) {
            ActivateDelay(startDelayTime, true);
        }
        else if (delayTime <= 0 && isDelay == true) {
            curState = FSMState.Patrol;
            navAgent.speed = boatSpeed;
            isDelay = false;
            return;
        }
        curState = FSMState.Idle;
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

        // Set owner of cannonballs
        rightCannonball.GetComponent<BotCBallCollision>().owner = this;
        leftCannonball.GetComponent<BotCBallCollision>().owner = this;

        // Shoot cannonballs
        rightCannonball.GetComponent<Rigidbody>().velocity = transform.right * -shotForce;
        leftCannonball.GetComponent<Rigidbody>().velocity = transform.right * shotForce;

        // Destroy cannonballs after x seconds
        Destroy(rightCannonball, 1f);
        Destroy(leftCannonball, 1f);
    }

    //Checks collision of cannonball
    void OnCollisionEnter(Collision collision) {
        
        //Reduce health
        if (collision.gameObject.tag == "Bullet")
            //health -= collision.gameObject.GetComponent<Cannonball>().damage;
            health -= 1;
        if (collision.gameObject.tag == "Player")
        {
            curState = FSMState.Idle;
        }
    }

    /// Find the next semi-random patrol point
    protected void FindNextPoint() {
        print("Finding next point");
        int rndIndex = Random.Range(0, pointList.Length);
        float rndRadius = 10.0f;

        Vector3 rndPosition = Vector3.zero;
        patrolPos = pointList[rndIndex].transform.position + rndPosition;

        //Check Range
        //Prevent to decide the random point as the same as before
        if (IsInCurrentRange(patrolPos)) {
            rndPosition = new Vector3(Random.Range(-rndRadius, rndRadius), 0.0f, Random.Range(-rndRadius, rndRadius));
            patrolPos = pointList[rndIndex].transform.position + rndPosition;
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
            //Debug.Log("Distance: " + dist);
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

    /// Checks for player positions
    protected void checkPlayers()
    {
        float closest = Vector3.Distance(transform.position, playerTransform.position);
        for (int p = 0;p < PlayerList.Length;p++)
        {
            Transform targetTransform = PlayerList[p].transform;
            float dist = Vector3.Distance(transform.position, targetTransform.position);
            if (dist <= closest) {
                playerPos = targetTransform.position;
                closest = dist;
            }
        }
    }

    //Calls initialize method
    public void Activate()
    {
        Initialize();
    }

    private void ActivateDelay(int delay, bool status)
    {
        delayTime = delay;
        isDelay = status;
        StartCoroutine(UpdateDelay());
    }

    private IEnumerator UpdateDelay()
    {
        while (delayTime >= 0)
        {
            delayTime--;
            yield return new WaitForSeconds(1f);
        }

    }

}
