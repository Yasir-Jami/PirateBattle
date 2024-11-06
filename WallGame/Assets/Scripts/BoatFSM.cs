using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

    private float cooldown = 1.0f;
    private bool firedRecently = false;

    //Whether the NPC is destroyed or not
    private bool bDead = false;
    private int health = 99;

    // We overwrite the deprecated built-in `rigidbody` variable.
    new private Rigidbody rigidbody;

    //Player Transform
    private Transform playerTransform;

    //Next destination position of the NPC Tank
    private Vector3 destPos;
    private Vector3 entryPos;

    //List of points for patrolling, spawning
    private GameObject[] pointList;
    private GameObject[] entryList;

    //Cannonball shooting rate
    public float shootRate = 3.0f;
    public float elapsedTime = 0.0f;
    public float maxFireAimError = 0.001f;

    // Patrolling Radius
    public float patrollingRadius = 100.0f;
    public float attackRadius = 200.0f;
    public float playerNearRadius = 300.0f;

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

        //Set Random destination point first
        FindNextPoint();

        //Get the target enemy(Player)
        GameObject objPlayer = GameObject.FindGameObjectWithTag("Player");
        playerTransform = objPlayer.transform;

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

        //Update the time
        elapsedTime += Time.deltaTime;

        //Go to dead state is no health left
        if (health <= 0)
            curState = FSMState.Dead;
    }

    /// Entry State
    protected void UpdateEntryState() {

        //Check if point is reached
        if (Vector3.Distance(transform.position, entryPos) <= 0) {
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
        //Find another random patrol point if the current point is reached
         if (Vector3.Distance(transform.position, destPos) <= patrollingRadius) {
            print("Reached the destination point\ncalculating the next point");
            FindNextPoint();
        }
        //Check the distance with player ship
        //When the distance is near, transition to chase state
        else if (Vector3.Distance(transform.position, playerTransform.position) <= playerNearRadius) {
            print("Switch to Chase Position");
            //FireCannon();
            curState = FSMState.Chase;
        }

        //Rotate to the target point
        Quaternion targetRotation = Quaternion.LookRotation(destPos - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * curRotSpeed);

        //Go Forward
        transform.Translate(Vector3.forward * Time.deltaTime * curSpeed);
    }

    /// Chase state
    protected void UpdateChaseState() {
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
        transform.Translate(Vector3.forward * Time.deltaTime * curSpeed);
    }

    /// Attack state
    protected void UpdateAttackState() {
        //Set the target position as the player position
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

        //Always Turn the cannon towards the player
        //Quaternion turretRotation = Quaternion.FromToRotation(frontVector, destPos - transform.position);
        //turret.rotation = Quaternion.Slerp(turret.rotation, turretRotation, Time.deltaTime * curRotSpeed);

        //Shoot the bullets
        //if (Mathf.Abs(Quaternion.Dot(turretRotation, turret.rotation)) > 1.0f - maxFireAimError) {
        //    ShootBullet();
        //}
    }

    /// Dead state
    protected void UpdateDeadState() {
        //Show the dead animation with some physics effects
        if (!bDead) {
            bDead = true;
        }
    }

    /// Shoot the Cannonballs from the Cannons
    private void FireCannon() {
        if (elapsedTime >= shootRate) {
            //Spawn cannonballs
            GameObject rightCannonball = Instantiate(CannonBall, RightCannonPoint.transform.position, Quaternion.identity) as GameObject;
            GameObject leftCannonball = Instantiate(CannonBall, LeftCannonPoint.transform.position, Quaternion.identity) as GameObject;
            elapsedTime = 0.0f;

            // Shoot cannonballs
            rightCannonball.GetComponent<Rigidbody>().velocity = transform.right * -shotForce;
            leftCannonball.GetComponent<Rigidbody>().velocity = transform.right * shotForce;

            // Destroy cannonballs after x seconds
            Destroy(rightCannonball, 3f);
            Destroy(leftCannonball, 3f);
        }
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
        for (int p = 0;p <= entryList.Length;p++) {
            if (p == 0) {
                entryPos = entryList[p].transform.position;
                closest = Vector3.Distance(transform.position, entryList[p].transform.position); 
            }
            float dist = Vector3.Distance(transform.position, entryList[p].transform.position);
            if (dist <= closest) {
                entryPos = entryList[p].transform.position;
            }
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

}
