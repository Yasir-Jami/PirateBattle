using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ShipDamageAnimation : MonoBehaviour
{
    public ParticleSystem SmokeEffect;  // Drag your smoke particle system here in the Inspector
    public ParticleSystem FireEffect; // Drag your fire particle system in the inspector
    public ParticleSystem ExplosionEffect; // Drag your explosion effect system in the inspector
    private Collider shipCollider; // Collider to detect clicks
    private int clickCount = 0; // Variable to track clicks
    private bool isSinking = false;
    private float sinkSpeed = 1f;
    private bool startExplosionScaling = false;
    private Quaternion targetRotation;
    private float rotationSpeed = 2.0f;
    private float explosionScaleFactor = 1.0f;
    private Vector3 explosionInitialScale;
    private bool startRotation = false; // To control rotation
    private float explosionScaleSpeed = 1.5f; // Speed at which the explosion scales

    void Start()
    {
        // Ensure the smoke effect is not playing at the start
        SmokeEffect.Stop();
        FireEffect.Stop();
        // Check if the game object has the collider attached
        shipCollider = GetComponent<Collider>();
        if (shipCollider == null)
        {
            Debug.LogError("No Collider found on this GameObject! Please attach a collider. ");

        }
        ExplosionEffect.Stop();
        shipCollider = GetComponent<Collider>();
        targetRotation = Quaternion.Euler(0, 0, 45);
        explosionInitialScale = ExplosionEffect.transform.localScale;
    }

    void OnMouseDown()
    {
        // Check if collider is attached and register clicks
        if (shipCollider != null)
        {
            clickCount++;

            if (clickCount == 1)
            {
                Debug.Log("Playing smoke effect");
                SmokeEffect.Play();  // Play smoke effect on the first click
            }
            else if (clickCount == 2)
            {
                Debug.Log("Playing fire effect");
                SmokeEffect.Stop();   // Stop smoke effect if it's still playing
                FireEffect.Play();    // Play fire effect on the second click
                Debug.Log("Fire effect should be playing now");
            }
            else if (clickCount == 3)
            {
                Debug.Log("Stopping fire effect and playing explosion effect");
                SmokeEffect.Stop();
                FireEffect.Stop();
                // Play the explosion effect and set the initial scale larger
                ExplosionEffect.transform.localScale = explosionInitialScale * 3.0f; // Start with a larger explosion scale
                ExplosionEffect.Play();
                isSinking = true;
                startExplosionScaling = true;
                startRotation = true; // Start rotation on third click
            }
        }
    }
    void Update()
    {
        if (startRotation)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            if (Quaternion.Angle(transform.rotation, targetRotation) < 1f)
            {
                startRotation = false;
                isSinking = true;
            }
        }
        if (isSinking)
        {
            //transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            transform.position += Vector3.down * (sinkSpeed * 2f) * Time.deltaTime; // Increase speed to make it sink faster

            // Explosion effect scaling as the ship sinks
            //explosionScaleFactor += Time.deltaTime * explosionScaleSpeed;
            //ExplosionEffect.transform.localScale = explosionInitialScale * explosionScaleFactor;
            if (startExplosionScaling)
            {
                // Increase the scale of the explosion gradually
                explosionScaleFactor += Time.deltaTime * explosionScaleSpeed; // Ensure explosion scales up
                ExplosionEffect.transform.localScale = explosionInitialScale * explosionScaleFactor;

                // Stop scaling when ship disappears (e.g., reaches a depth or time threshold)
                if (explosionScaleFactor >= 2.0f)
                {
                    ExplosionEffect.Stop();
                    startExplosionScaling = false;
                }
            }
            // Check if the ship has sunk below a certain point
            if (transform.position.y < -3f)
            {
                ExplosionEffect.Stop(); // Stop the explosion as the ship disappears
                gameObject.SetActive(false); // Hide the ship
            }
        }
    }
}

