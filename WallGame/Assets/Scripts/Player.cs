using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using UnityEngine;

public class Player : MonoBehaviour
{
    public ParticleSystem SmokeEffect;  // Drag your smoke particle system here in the Inspector
    public ParticleSystem FireEffect; // Drag your fire particle system in the inspector
    public ParticleSystem ExplosionEffect;
    public int health;
    public int score;
    public bool isInvincible = false; // Tracks if the ship is invincible
    private float invincibilityDuration = 2f; // Duration for invincibility after taking a hit
    [SerializeField] private ColourChange Ship;
    private string ShipName;

    // Start is called before the first frame update
    void Start()
    {
        this.health = 3;
        this.score = 0;
        if (SmokeEffect != null)
        {
            SmokeEffect.Stop();
        }
        if (FireEffect != null) {
            FireEffect.Stop();
        }
        if (ExplosionEffect != null) {
            ExplosionEffect.Stop();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddScore(Player player, int score)
    {
        player.score += score;
        UnityEngine.Debug.Log(this.name + "'s score: " + player.score);
    }

    public void TakeDamage(int health)
    {
        // Check if the ship is invincible; if so, ignore the damage
        if (isInvincible) return;

        this.health -= 1;
        UnityEngine.Debug.Log(this.name + "'s health: " + this.health);

        // Start the invincibility period
        //StartCoroutine(InvincibilityCooldown());

        if (this.health == 2)
        {
            UnityEngine.Debug.Log("Playing smoke effect");
            SmokeEffect.Play();
            StartCoroutine(InvincibilityCooldown());
        }

        if (this.health == 1)
        {
            UnityEngine.Debug.Log("Playing fire effect");
            FireEffect.Play();
            StartCoroutine(InvincibilityCooldown());
        }
        

        if (this.health < 1) {
            FireEffect.Stop();
            SmokeEffect.Stop();
            ExplosionEffect.Play();
            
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
        // Disable Rigidbody or make it kinematic to avoid interference from physics
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true; // Set Rigidbody to Kinematic to ignore physics interactions
        }
        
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

    // Detect collisions between the GameObjects with Colliders attached
    void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.tag == "Cannonball")
        {
            CannonballCollision cannonball = collision.gameObject.GetComponent<CannonballCollision>();
            // Check if the cannonball's shooter is not this player
            if (cannonball != null && cannonball.owner != this)
            {
                TakeDamage(1);
            }
        }

        if (collision.gameObject.tag == "BotCannonBall")
        {
            BotCBallCollision cannonball = collision.gameObject.GetComponent<BotCBallCollision>();
            // Check if the cannonball's shooter is not this player
            if (cannonball != null && cannonball.owner != this)
            {
                TakeDamage(1);
            }
        }

        // Check if other ship has rammed you
        if (collision.gameObject.tag == "Player" || collision.gameObject.tag == "Bot")
        {
            Rigidbody rb = collision.gameObject.transform.GetComponent<Rigidbody>();
            var currentSpeed = rb.velocity.magnitude;
            if (collision.gameObject.tag == "Player") {
                // Check other player's current speed to see if it should deal damage
                Player otherShip = collision.gameObject.GetComponent<Player>();
                //UnityEngine.Debug.Log("Magnitude: " + rb.velocity.magnitude);
                //var currentSpeed = rb.velocity.magnitude;

                // needs adjustment
                if (currentSpeed > 5)
                {
                    // Add score if rammed ship is not invincible
                    if (!this.isInvincible)
                    {
                        //UnityEngine.Debug.Log("Rammed by " + collision.gameObject);
                        otherShip.AddScore(otherShip, 1);
                        TakeDamage(1);
                    }
                    
                }
            }

            if (collision.gameObject.tag == "Bot") {
                // Check if other bot ship's speed is fast enough to deal damage
                BoatFSM otherShip = collision.gameObject.GetComponent<BoatFSM>();
                //UnityEngine.Debug.Log("Magnitude: " + rb.velocity.magnitude);
                //var currentSpeed = rb.velocity.magnitude;

                // needs adjustment
                if (currentSpeed > 5)
                {
                    // Add score if rammed ship is not invincible
                    if (!this.isInvincible)
                    {
                        //UnityEngine.Debug.Log("Rammed by " + collision.gameObject);
                        TakeDamage(1);
                    }
                    
                }
            }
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
        rb.AddForce(push * 50.0f, ForceMode.Impulse);
    }
}