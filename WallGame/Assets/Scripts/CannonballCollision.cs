using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class CannonballCollision : MonoBehaviour
{
    public Player owner;

    //Multiple Particle effects
    public ParticleSystem Spark;
    public ParticleSystem Flash;
    public ParticleSystem Fire;
    public ParticleSystem Smoke;

    // Start is called before the first frame update
    void Start()
    {

    }

    void OnCollisionEnter(Collision collision)
    {
        // Same behavior for hitting a player or bot
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Bot"))
        {
            if (collision != null && owner != null) {
                // Check if it hits a player besides own ship
                if (collision.gameObject.name != owner.name)
                {
                    destroyCannonball();
                }
            }
        }

        // Explode on terrain
        else if (collision.gameObject.tag == "Terrain" || collision.gameObject.tag == "Barrier")
        {
            //Debug.Log(collision.gameObject.tag);
            destroyCannonball();
        }
    }
    
    public void destroyCannonball()
    {
        activateEffects();
        this.GetComponent<Renderer>().enabled = !GetComponent<Renderer>().enabled;
        Destroy(this.GetComponent<Rigidbody>());
        Destroy(this.gameObject, 0.50f);
    }

    //Starts all of the effects
    private void activateEffects()
    {
        Spark.Play();
        Flash.Play();
        Fire.Play();
        Smoke.Play();
    }

}
