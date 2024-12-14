using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.AI;

public class Player : MonoBehaviour
{
    //For the cannonfire button
    //public GameObject fireButton;
    public ShipFire firingMechanism;

    public ParticleSystem SmokeEffect;  // Drag your smoke particle system here in the Inspector
    public ParticleSystem FireEffect; // Drag your fire particle system in the inspector
    public ParticleSystem ExplosionEffect;
    // Player statistics
    public int health;
    public int score;
    public int shipsHit;
    public int shipsSunk;
    public bool isSunk = false;
    public bool isInvincible = false; // Tracks if the ship is invincible
    // Points accrued for hitting or sinking a ship
    private int hitScore = 1;
    private int sinkScore = 3;
    // Prevent score from rapidly accumulating
    private float scoreCooldown = 0.05f;
    private float lastScoredTime = 0f;
    private bool scoredRecently = false;
    private float invincibilityDuration = 2f; // Duration of invincibility after taking a hit
    [SerializeField] private ColourChange Ship;
    private string ShipName;

    // Start is called before the first frame update
    void Start()
    {
        this.health = 5;
        if (SmokeEffect != null)
        {
            SmokeEffect.Stop();
        }
        if (FireEffect != null)
        {
            FireEffect.Stop();
        }
        if (ExplosionEffect != null)
        {
            ExplosionEffect.Stop();
        }
        /*
        if (firingMechanism)
        {
            firingMechanism.EnableFiring();  
        }
        */
    }

    // Update is called once per frame
    void Update()
    {
        if (scoredRecently)
        {
            scoredRecently = getScoreCooldown();
        }
    }

    public void AddScore(Player player, int score)
    {
        if (!player.scoredRecently && !this.isInvincible)
        {
            player.scoredRecently = true;
            player.lastScoredTime = Time.time;

            // Check if ship was sunk
            if (score == sinkScore)
            {
                player.shipsSunk += 1;
                //UnityEngine.Debug.Log($"{this.name} ships sunk: {player.shipsSunk}");
            }

            // Add score and ships hit
            player.score += score;
            player.shipsHit += 1;
            //UnityEngine.Debug.Log($"{this.name}'s score: {player.score}");
            //UnityEngine.Debug.Log($"{this.name} ships hit: {player.shipsHit}");
        }
    }

    public void TakeDamage(int health)
    {
        // Check if the ship is invincible; if so, ignore damage
        if (isInvincible) return;

        this.health -= 1;
        //UnityEngine.Debug.Log(this.name + "'s health: " + this.health);

        if (this.health == 4)
        {
            //UnityEngine.Debug.Log("Playing smoke effect");
            SmokeEffect.Play();
            StartCoroutine(InvincibilityCooldown());
        }

        if (this.health == 2)
        {
            //UnityEngine.Debug.Log("Playing fire effect");
            FireEffect.Play();
            StartCoroutine(InvincibilityCooldown());
        }

        if (this.health <= 0)
        {
            FireEffect.Stop();
            SmokeEffect.Stop();
            ExplosionEffect.Play();
            this.isSunk = true;

            // Start sinking animation and destroy the ship after it
            StartCoroutine(SinkAndDestroy());
        }
    }

    private IEnumerator InvincibilityCooldown()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    private IEnumerator SinkAndDestroy()
    {
        //fireButton.SetActive(false);
        if (firingMechanism)
        {
            firingMechanism.DisableFiring();  
        }
        // Disable Rigidbody or make it kinematic to avoid interference from physics
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Destroy rigidbody to prevent score accumulation
            Destroy(rb);
        }
        Destroy(GetComponent<PlayerMovement>());
        Destroy(GetComponent<Collider>());

        // Rotate the ship to simulate sinking from the back
        Quaternion targetRotation = Quaternion.Euler(90f, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
        float rotationSpeed = 2f; // Adjust as needed for smoother rotation

        // Rotate the ship to the target rotation
        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            yield return null;
        }

        // Set final rotation to ensure it's exactly 90 degrees
        transform.rotation = targetRotation;

        // Continuously move the ship downward to simulate sinking
        float sinkSpeed = 1.5f; // Adjust to control the sinking speed
        float destroyDelay = 1.5f; // Time to wait before destroying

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

    // Increments stats for attacking ship and checks if the hit player has been sunk
    private void CheckHit(Player ship)
    {
        if (this.isInvincible) { return; }
        TakeDamage(1);
        // Add score based on if ship has been sunk or just hit
        if (this.isSunk)
        {
            ship.AddScore(ship, sinkScore);
        }
        else
        {
            ship.AddScore(ship, hitScore);
        }
    }

    private bool getScoreCooldown()
    {
        if (scoredRecently)
        {
            float currentTime = Time.time;
            float diffSecs = currentTime - lastScoredTime;
            if (diffSecs >= scoreCooldown)
            {
                return scoredRecently = false;
            }
        }
        return scoredRecently;
    }

    // Detect collisions between the GameObjects with Colliders attached
    void OnCollisionEnter(Collision collision)
    {
        // Hit by player cannonball
        if (collision.gameObject.tag == "Cannonball")
        {
            CannonballCollision cannonball = collision.gameObject.GetComponent<CannonballCollision>();
            Player ship = cannonball.owner;
            UnityEngine.Debug.Log(ship);

            // Check if the cannonball's shooter is not this player
            if (cannonball != null && cannonball.owner != this)
            {
                CheckHit(ship);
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

        // Check if another ship has rammed you
        if (collision.gameObject.tag == "Player")
        {
            UnityEngine.Debug.Log("Collision with " + collision.gameObject);
            Player otherShip = collision.gameObject.GetComponent<Player>();
            Rigidbody otherRb = collision.gameObject.transform.GetComponent<Rigidbody>();
            var currentSpeed = this.GetComponent<Rigidbody>().velocity.magnitude;
            var otherShipSpeed = otherRb.velocity.magnitude;
            //PlayerMovement pMove = collision.gameObject.GetComponent<PlayerMovement>();

            //UnityEngine.Debug.Log("[Player] otherShipImpulse: " + collision.impulse);
            //UnityEngine.Debug.Log("[Player] currentSpeed: " + currentSpeed);
            //UnityEngine.Debug.Log("[Player] otherShipSpeed: " + otherShipSpeed);

            //pMove.stopShip(GetComponent<Rigidbody>());
            this.GetComponent<PlayerMovement>().stopShip(this.GetComponent<Rigidbody>());

            // Check other player's current speed to see if it should deal damage
            //if (currentSpeed > 1.0f && currentSpeed > otherShipSpeed)
            if (currentSpeed < otherShipSpeed)
            {
                // Take damage and add score to ramming ship if this ship is not invincible
                CheckHit(otherShip);
                otherShip.Bounce(-collision.GetContact(0).normal);
                UnityEngine.Debug.Log("Inside Player Bounce");
                return;
            }
            UnityEngine.Debug.Log("Outside Player Bounce");
            otherShip.Bounce(-collision.GetContact(0).normal);
        }

        if (collision.gameObject.tag == "Bot")
        {
            this.GetComponent<PlayerMovement>().stopShip(this.GetComponent<Rigidbody>());
            UnityEngine.Debug.Log("Collision with " + collision.gameObject);
            // Check if other bot ship's speed is fast enough to deal damage
            BoatFSM otherShip = collision.gameObject.GetComponent<BoatFSM>();
            var currentSpeed = this.GetComponent<Rigidbody>().velocity.magnitude;
            NavMeshAgent otherAgent = collision.gameObject.GetComponent<NavMeshAgent>();

            UnityEngine.Debug.Log("[Player] currentSpeed: " + currentSpeed);
            UnityEngine.Debug.Log("NavVel: " + otherAgent.velocity.magnitude);
            
            if (currentSpeed < otherAgent.velocity.magnitude)
            {
                // Take damage if rammed ship is not invincible
                if (!this.isInvincible)
                {
                    TakeDamage(1);
                }
                otherShip.Bounce(-collision.GetContact(0).normal);
                UnityEngine.Debug.Log("Inside Bot Bounce");
                return;
            }
            UnityEngine.Debug.Log("Outside Bot Bounce");
            otherShip.Bounce(-collision.GetContact(0).normal);
        }

        if (collision.gameObject.tag == "Terrain" || collision.gameObject.tag == "Barrier")
        {
            this.GetComponent<PlayerMovement>().stopShip(this.GetComponent<Rigidbody>());
        }
    }

    public void SetShipColour(Color shipColor)
    {
        Ship.AlterColor(shipColor);
    }

    public void setShipName(string name)
    {
        ShipName = name;
    }

    public void Bounce(Vector3 push)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.AddForce(push * 2500.0f, ForceMode.Impulse);
    }
}