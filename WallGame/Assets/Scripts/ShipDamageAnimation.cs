using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ShipDamageAnimation : MonoBehaviour
{
    public ParticleSystem SmokeEffect;  // Drag your smoke particle system here in the Inspector
    public ParticleSystem FireEffect; // Drag your fire particle system in the inspector
    private Collider shipCollider; // Collider to detect clicks
    private int clickCount = 0; // Variable to track clicks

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
        }
    }
}

