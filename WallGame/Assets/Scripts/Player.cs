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
    public Movement movement;
    [Header("Ship Visual Effects")]
    public ParticleSystem SmokeEffect;  // Drag your smoke particle system here in the Inspector
    public ParticleSystem FireEffect; // Drag your fire particle system in the inspector
    public ParticleSystem ExplosionEffect;
    [Header("Player Statistics")]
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
        // Prevent rapid accumulation of score
        if (!player.scoredRecently)
        {
            player.scoredRecently = true;
            player.lastScoredTime = Time.time;

            // Check if ship was sunk
            if (score == sinkScore)
            {
                player.shipsSunk += 1;
                player.shipsHit -= 1;
            }

            // Add score and ships hit
            player.shipsHit += 1;
            player.score = (shipsSunk * sinkScore) + shipsHit;
        }
    }

    public void TakeDamage(int health)
    {
        // Check if the ship is invincible; if so, ignore damage
        if (this.isInvincible) return;
        this.health -= 1;

        // When ship is not being sunk
        if (this.health > 0)
        {
            StartCoroutine(InvincibilityCooldown());
        }
        
        if (this.health == 4)
        {
            SmokeEffect.Play();
        }

        else if (this.health == 2)
        {
            FireEffect.Play();
        }

        else if (this.health <= 0)
        {
            FireEffect.Stop();
            SmokeEffect.Stop();
            ExplosionEffect.Play();
            this.isSunk = true;

            // Start sinking animation and destroy the ship afterwards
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
        isInvincible = true;
        //fireButton.SetActive(false);
        if (firingMechanism)
        {
            firingMechanism.DisableFiring();  
        }
        /*
        // Disable Rigidbody or make it kinematic to avoid interference from physics
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Destroy rigidbody to prevent score accumulation
            Destroy(rb);
        }*/
        Destroy(GetComponent<Rigidbody>());
        Destroy(GetComponent<Movement>());
        Destroy(GetComponent<NavMeshAgent>());
        //Destroys both colliders
        Destroy(GetComponent<Collider>());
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
        float sinkSpeed = 2.5f; // Adjust to control the sinking speed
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

    // Increments stats for attacking ship and checks if the hit player has been sunk
    private void CheckHitOnSelf(Player attackingShip)
    {
        if (this.isInvincible) return;
        TakeDamage(1);

        // Add score based on if ship has been sunk or just hit
        if (this.isSunk)
        {
            attackingShip.AddScore(attackingShip, sinkScore);
        }
        else
        {
            attackingShip.AddScore(attackingShip, hitScore);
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

            // Check if the cannonball's shooter is not this player
            if (cannonball != null && cannonball.owner != this)
            {
                CheckHitOnSelf(ship);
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

        // Check if another player has rammed you
        if (collision.gameObject.tag == "Player")
        {
            //UnityEngine.Debug.Log("Collision with " + collision.gameObject);
            Player otherShip = collision.gameObject.GetComponent<Player>();
            otherShip.Bounce(-collision.GetContact(0).normal);
            return;
        }

        //Checks if a bot has rammed you
        if (collision.gameObject.tag == "Bot")
        {
            BoatFSM otherShip = collision.gameObject.GetComponent<BoatFSM>();
            otherShip.Bounce(-collision.GetContact(0).normal);
            return;
        }

        //Checks and stops ship if player ran into terrain
        if (collision.gameObject.tag == "Terrain" || collision.gameObject.tag == "Barrier")
        {
            movement.stopShip();
        }
    }

    
    //Determines if this ship rammed other ship
    public void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "Player" || collider.gameObject.tag == "Bot")
        {
            //Checks if player rammed this ship
            if (collider.gameObject.tag == "Player") {
                Player otherShip = collider.gameObject.GetComponent<Player>();

                //Checks if fast enough to damage
                if (movement.navAgent && movement.navAgent.velocity.magnitude > 25.0f)
                {
                    // Add score if our ship is not invincible
                    if (!this.isInvincible)
                    {
                        otherShip.CheckHitOnSelf(this);
                    }
                    movement.stopShip();
                    //UnityEngine.Debug.Log("Inside Player Trigger");
                    return;
                }
                movement.stopShip();
                //UnityEngine.Debug.Log("Outside Player Trigger");
                return;
            }

            //Checks if bot rammed this boat
            if (collider.gameObject.tag == "Bot") {
                // Gets the Bot Components
                BoatFSM otherShip = collider.gameObject.GetComponent<BoatFSM>();

                // Checks if fast enough to damage
                if (movement.navAgent && movement.navAgent.velocity.magnitude > 25.0f)
                {
                    //this.AddScore(this, 1);
                    //otherShip.TakeDamage(1);
                    otherShip.checkHitOnSelf(this);
                    movement.stopShip();

                    //UnityEngine.Debug.Log("Inside Bot Trigger");
                    return;
                }
                movement.stopShip();
                //UnityEngine.Debug.Log("Outside Bot Trigger");
            }

        }
    }

    //Sets the colour of the ship
    public void SetShipColour(Color shipColor)
    {
        Ship.AlterColor(shipColor);
    }

    // Sets the name of the ship
    public void setShipName(string name)
    {
        ShipName = name;
    }

    //Bounces the ship away from whatever collided with it
    public void Bounce(Vector3 push)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.AddForce(push * 2500.0f, ForceMode.Impulse);
    }
}