using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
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

    //Values for health, invincibility and boolean if dead
    private bool bDead = false;
    public int health = 3;
    public bool isInvincible = false; // Tracks if the ship is invincible
    public bool isSunk = false;
    private float invincibilityDuration = 2f; // Duration for invincibility after taking a hit
    public bool isColliding = false;

    //Player List
    private GameObject[] PlayerList;

    //Next destination position of the NPC Boat
    public Vector3 playerPos;
    private Vector3 patrolPos;
    private Vector3 entryPos;

    //List of points for patrolling, spawning
    private GameObject[] pointList;
    private GameObject[] entryList;

    //Cannonball shooting rate
    public float shootRate = 5.0f;

    // Patrolling Radius
    public float patrollingRadius = 30.0f;
    public float RamRadius = 150.0f;

    //Reference to Rigidbody
    Rigidbody rb;

    //Nav Agent values
    private NavMeshAgent navAgent;
    [SerializeField] float boatSpeed;
    [SerializeField] float angularSpeed;
    [SerializeField] float acceleration;
    [SerializeField] float stopDist;
    [SerializeField] bool autoBrake;
    [SerializeField] float agentRadius;

    //Delay Effect values
    public int startDelayTime = 2;
    public int delayTime = 0;
    public bool isDelay = false;

    //Particle Effects
    public ParticleSystem SmokeEffect;
    public ParticleSystem FireEffect; 
    public ParticleSystem ExplosionEffect;

    //Sound for the cannons
    public AudioSource cannonFireSound;

    [SerializeField] private ColourChange Ship;

    //Sets the state of the object to None
    public void SetNone() {
        curState = FSMState.None;
        DisableFiring();
        Destroy(GetComponent<NavMeshAgent>());
        Destroy(GetComponent<Rigidbody>());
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

        //Stops all effects
        if (SmokeEffect != null)
        {
            SmokeEffect.Stop();
        }
        if (FireEffect != null) {
            FireEffect.Stop();
        }
        //UnityEngine.Debug.Log("ExplosionEffect");
        if (ExplosionEffect != null) {
            ExplosionEffect.Stop();
        }

        //Get the list of patrol points
        pointList = GameObject.FindGameObjectsWithTag("PatrolPoint");

        //Get the list of entry points
        entryList = GameObject.FindGameObjectsWithTag("EntryPoint");

        //Get the list of players
        PlayerList = GameObject.FindGameObjectsWithTag("Player");

        navAgent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();

        //Sets patrol and entry points
        FindNextPoint();
        FindClosestEntryPoint();

        //Debug.Log("Entry Pos: " + entryPos);

        curCooldown = cooldown;

        //Get the target enemy(Player)
        //UnityEngine.Debug.Log("List Length: " + PlayerList.Length);
        if (PlayerList.Length == 0) {
            playerPos = transform.position;
        }
        else {
            playerPos = PlayerList[0].transform.position;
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

        //Get the list of players, finds the closest one
        PlayerList = GameObject.FindGameObjectsWithTag("Player");
        checkPlayers();

        //Checks if no players in game -> state = None
        if (PlayerList.Length == 0)
        {
            SetNone();
        }

        //Go to dead state is no health left
        if (health <= 0)
            curState = FSMState.Dead;
    }

    //Fixed update override
    protected override void FSMFixedUpdate()
    {

    }

    /// Entry State
    protected void UpdateEntryState() {

        //Debug.Log(Vector3.Distance(transform.position, entryPos));

        if (!navAgent.pathPending)
        {
            navAgent.SetDestination(entryPos);
        }
        navAgent.speed = boatSpeed;

        rb.isKinematic = true;

        //Check if point is reached
        if (Vector3.Distance(transform.position, entryPos) <= 20) {
            rb.isKinematic = false;
            curState = FSMState.Patrol;
        }

    }

    /// Patrol state
    protected void UpdatePatrolState() {

        //Debug.Log("NavAgent: " + navAgent);
        //UnityEngine.Debug.Log("PathPending: " + navAgent.pathPending);
        //UnityEngine.Debug.Log("PathStale: " + navAgent.isPathStale);
        if (!navAgent.pathPending)
        {
            navAgent.SetDestination(patrolPos);
        }
        if (navAgent.velocity.magnitude == 0 || navAgent.velocity.magnitude > 40)
        {
            navAgent.Move(Vector3.forward);
        }

        navAgent.speed = boatSpeed;

        //Find another random patrol point if the current point is reached
         if (Vector3.Distance(transform.position, patrolPos) <= patrollingRadius) {
            //print("Reached the destination point\ncalculating the next point");
            FindNextPoint();
        }
        //If colliding with bot, pauses the nav agent
        if (isColliding)
        {
            navAgent.isStopped = true;
        }

        if (Vector3.Distance(transform.position, playerPos) <= RamRadius) {
            //print("Switch to Ram Position");
            curState = FSMState.Ram;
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

        //UnityEngine.Debug.Log("playerTransform: " + playerTransform);
        if (playerPos == null)
        {
            curState = FSMState.Patrol;
            return;
        }
        else {
            //Set the destination as the player position
            if (!navAgent.pathPending && !isColliding)
            {
                navAgent.SetDestination(playerPos);
            }
            
            if (isColliding)
            {
                curState = FSMState.Idle;
                return;
            }

            //Check the distance with player boat
            float dist = Vector3.Distance(transform.position, playerPos);

            //Go back to patrol if player gets too far
            if (dist > RamRadius) {
                curState = FSMState.Patrol;
            }
            
        }
    }
    
    /// Idles at current position
    protected void UpdateIdleState() {
        navAgent.isStopped = true;

        //Initiate interval firing if not doing so already
        if (!isShooting)
        {
            InvokeRepeating("FireCannons", 3f, shootRate);
            isShooting = true;
        }

        if (delayTime <= 0 && isDelay == false) {
            ActivateDelay(startDelayTime, true);
        }
        else if (delayTime <= 0 && isDelay == true) {
            navAgent.isStopped = false;
            isDelay = false;
            isColliding = false;
            FindNextPoint();
            curState = FSMState.Patrol;
            return;
        }
        curState = FSMState.Idle;
    }

    /// Dead state
    protected void UpdateDeadState() {
        //Declares dead if not already
        if (!bDead) {
            bDead = true;
        }

        if (isShooting) {
            DisableFiring();
        }

        // Start sinking animation and destroy the ship after it
        StartCoroutine(SinkAndDestroy());

    }

    //Disables the interval firing
    private void DisableFiring()
    {
        CancelInvoke("FireCannons");
        isShooting = false;
    }

    /// Shoot the Cannonballs from the Cannons
    private void FireCannons() {

        if (cannonFireSound != null)
        {
            cannonFireSound.Play();
        }
        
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
        Destroy(rightCannonball, 2.0f);
        Destroy(leftCannonball, 2.0f);
    }

    /// Find the next patrol point
    protected void FindNextPoint() {
        //print("Finding next point");
        int rndIndex = Random.Range(0, pointList.Length);

        Vector3 rndPosition = Vector3.zero;
        patrolPos = pointList[rndIndex].transform.position + rndPosition;

        //Check Range
        //Prevent to decide the random point as the same as before
        if (IsInCurrentRange(patrolPos)) {
            FindNextPoint();
        }

    }

    protected void FindClosestEntryPoint() {
        float closest = 0;
        for (int p = 0;p < entryList.Length;p++) {

            //If at start, set to first value in array
            if (p == 0) {
                entryPos = entryList[p].transform.position;
                closest = Vector3.Distance(transform.position, entryList[p].transform.position); 
            }

            //Checks if distance is smaller than current closest value
            float dist = Vector3.Distance(transform.position, entryList[p].transform.position);
            if (dist <= closest) {
                entryPos = entryList[p].transform.position;
                closest = dist;
            }
            //UnityEngine.Debug.Log("Distance: " + dist);
        }
    }

    /// Check whether the next random position is the same as current tank position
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
        float closest = 0;
        for (int p = 0;p < PlayerList.Length;p++)
        {
            if (p == 0) {
                if (PlayerList[p] != null) {
                    playerPos = PlayerList[p].transform.position;
                    closest = Vector3.Distance(transform.position, PlayerList[p].transform.position);
                } 
            }
            if (PlayerList[p] != null) {
                float dist = Vector3.Distance(transform.position, PlayerList[p].transform.position);
                if (dist <= closest) {
                    playerPos = PlayerList[p].transform.position;
                    closest = dist;
                }
            }
        }
        //UnityEngine.Debug.Log("Closest: " + closest);
    }

    //Public call to initialize method
    public void Activate()
    {
        Initialize();
    }

    //Activates a delay Coroutine
    private void ActivateDelay(int delay, bool status)
    {
        delayTime = delay;
        isDelay = status;
        StartCoroutine(UpdateDelay());
    }

    //Enumerator for a delay timer
    private IEnumerator UpdateDelay()
    {
        while (delayTime >= 0)
        {
            delayTime--;
            yield return new WaitForSeconds(1f);
        }
    }

    //GameObject takes damage when called
    public void TakeDamage(int health)
    {
        // Check if the ship is invincible; if so, ignore the damage
        if (this.isInvincible) return;

        this.health -= 1;
        //UnityEngine.Debug.Log(this.name + "'s health: " + this.health);

        // Start the invincibility period
        //StartCoroutine(InvincibilityCooldown());

        if (this.health == 2)
        {
            //UnityEngine.Debug.Log("Playing smoke effect");
            SmokeEffect.Play();
            StartCoroutine(InvincibilityCooldown());
        }

        if (this.health == 1)
        {
            //UnityEngine.Debug.Log("Playing fire effect");
            FireEffect.Play();
            StartCoroutine(InvincibilityCooldown());
        }
        
        if (this.health <= 0) {
            FireEffect.Stop();
            SmokeEffect.Stop();
            ExplosionEffect.Play();

            //Switches to Dead
            this.isSunk = true;
            curState = FSMState.Dead;
        }
    }

    //Enumerator for invincibility timer
    private IEnumerator InvincibilityCooldown()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    //Enumerator sinks and destroys the ship
    private IEnumerator SinkAndDestroy()
    {
        //Destroys NavMeshAgent and rigidbody preventing unnecessary movement and collisions
        Destroy(GetComponent<NavMeshAgent>());
        Destroy(GetComponent<Rigidbody>());
        Destroy(GetComponent<Collider>());
        
        // Rotate the ship to simulate sinking from the back
        Quaternion targetRotation = Quaternion.Euler(90f, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
        float rotationSpeed = 1f; // Adjust as needed for smoother rotation

        // Rotate the ship to the target rotation
        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            yield return null;
        }

        // Set final rotation to ensure it's exactly 90 degrees
        transform.rotation = targetRotation;

        // Continuously move the ship downward to simulate sinking
        float sinkSpeed = 0.75f; // Adjust to control the sinking speed
        float destroyDelay = 2.5f; // Time to wait before destroying

        // Sinking loop
        float elapsed = 0f;
        while (elapsed < destroyDelay)
        {
            transform.position += Vector3.down * sinkSpeed * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Destroy the ship after the sinking animation
        Destroy(gameObject);
    }

    // Detect collisions between the GameObjects with Colliders attached
    void OnCollisionEnter(Collision collision)
    {
        // Hit by player cannonball
        if (collision.gameObject.tag == "Cannonball")
        {
            CannonballCollision cannonball = collision.gameObject.GetComponent<CannonballCollision>();
            Player ship = cannonball.owner;

            // Check if the cannonball's shooter is not this player
            if (cannonball != null && cannonball.owner != this)
            {
                if (this.isInvincible) return;

                TakeDamage(1);

                if (this.isSunk)
                {
                    ship.AddScore(ship, 3);
                }
                else
                {
                    ship.AddScore(ship, 1);
                }
                
            }
            return;
        }

        // Hit by bot cannonball
        if (collision.gameObject.tag == "BotCannonBall")
        {
            BotCBallCollision cannonball = collision.gameObject.GetComponent<BotCBallCollision>();
            // Check if the cannonball's shooter is not this player
            if (cannonball != null && cannonball.owner != this)
            {
                TakeDamage(1);
            }
            return;
        }

        // Check if other ship has rammed you
        if (collision.gameObject.tag == "Player" || collision.gameObject.tag == "Bot")
        {
            UnityEngine.Debug.Log("Collision with " + collision.gameObject);
            Rigidbody rb = collision.gameObject.transform.GetComponent<Rigidbody>();
            var otherSpeed = rb.velocity.magnitude;
            //var currentSpeed = this.GetComponent<Rigidbody>().velocity.magnitude;
            isColliding = true;

            //Checks if player rammed this ship
            if (collision.gameObject.tag == "Player") {
                //PlayerMovement pMove = collision.gameObject.GetComponent<PlayerMovement>();
                //pMove.stopShip(rb);
                // Gets Player Component
                Player otherShip = collision.gameObject.GetComponent<Player>();

                /*
                //if (currentSpeed > 1.0f && currentSpeed > otherSpeed)
                if (otherShip.movement.navAgent.velocity.magnitude > movement.navAgent.velocity.magnitude)
                {
                    // Add score if rammed ship is not invincible
                    if (!this.isInvincible)
                    {
                        //UnityEngine.Debug.Log("Rammed by " + collision.gameObject);
                        //otherShip.AddScore(otherShip, 1);
                        //TakeDamage(1);
                        curState = FSMState.Idle;
                    }
                    UnityEngine.Debug.Log("Inside Player Bounce");
                    otherShip.Bounce(-collision.GetContact(0).normal);
                    return;
                }
                */
                curState = FSMState.Idle;
                UnityEngine.Debug.Log("Outside Player Bounce");
                otherShip.Bounce(-collision.GetContact(0).normal);
                return;
            }

            //Checks if bot rammed this boat
            if (collision.gameObject.tag == "Bot") {
                // Gets the Bot Component
                BoatFSM otherShip = collision.gameObject.GetComponent<BoatFSM>();
                /*
                NavMeshAgent otherNavAgent = collision.gameObject.GetComponent<NavMeshAgent>();

                // Checks nav agent velocity
                if (otherNavAgent.velocity.magnitude > 25.0f)
                {
                    //Damage if both bots are vulnerable
                    if (!this.isInvincible)
                    {
                        //UnityEngine.Debug.Log("Rammed by " + collision.gameObject);
                        //TakeDamage(1);
                        curState = FSMState.Idle;
                    }
                    //Bounce other ship and return
                    UnityEngine.Debug.Log("Inside Bot Bounce");
                    otherShip.Bounce(-collision.GetContact(0).normal);
                    return;
                }
                */
                curState = FSMState.Idle;
                UnityEngine.Debug.Log("Outside Bot Bounce");
                otherShip.Bounce(-collision.GetContact(0).normal);
            }
        }
    }

    //Determines if this ship rammed other ship
    public void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "Player" || collider.gameObject.tag == "Bot")
        {
            //UnityEngine.Debug.Log("Trigger by " + collider.gameObject);

            //Checks if player rammed this ship
            if (collider.gameObject.tag == "Player") {
                Player otherShip = collider.gameObject.GetComponent<Player>();

                if (navAgent && navAgent.velocity.magnitude > 25.0f)
                {
                    // Damages other ship if this ship is vulnerable
                    if (!this.isInvincible)
                    {
                        otherShip.TakeDamage(1);
                    }
                    //UnityEngine.Debug.Log("Inside Player Trigger");
                    return;
                }
                //UnityEngine.Debug.Log("Outside Player Trigger");
                return;
            }

            //Checks if bot rammed this boat
            if (collider.gameObject.tag == "Bot") {
                // Gets the Bot Components
                BoatFSM otherShip = collider.gameObject.GetComponent<BoatFSM>();

                //Checks the speed of this ship
                if (navAgent && navAgent.velocity.magnitude > 25.0f)
                {
                    // Damages other ship if this ship is vulnerable
                    if (!this.isInvincible)
                    {
                        otherShip.TakeDamage(1);
                    }
                    //UnityEngine.Debug.Log("Inside Bot Trigger");
                    return;
                }
                //UnityEngine.Debug.Log("Outside Bot Trigger");
            }

        }
    }

    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Player" || collision.gameObject.tag == "Bot")
        {
            //UnityEngine.Debug.Log("Collision ended with " + collision.gameObject);
            isColliding = false;
            navAgent.isStopped = false;
        }
    }

    //Sets the ship colour using ColourChange
    public void SetShipColour(Color shipColor)
    {
        Ship.AlterColor(shipColor);
    }

    //Recreates and sets the navAgent
    private void setNavAgent()
    {
        navAgent.speed = boatSpeed;
        navAgent.angularSpeed = angularSpeed;
        navAgent.acceleration = acceleration;
        navAgent.autoBraking = autoBrake;
        navAgent.radius = agentRadius;
    }

    //Bounces the ship backwards when colliding with an object
    public void Bounce(Vector3 push)
    {
        navAgent.isStopped = true;
        rb.AddForce(push * 2500.0f, ForceMode.Impulse);
        navAgent.isStopped = false;
    }

}
