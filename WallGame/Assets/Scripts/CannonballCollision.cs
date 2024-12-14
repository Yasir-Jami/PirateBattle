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
        if (collision.gameObject.name != "Water" || collision.transform.tag != "BotCannonBall" || collision.transform.tag != "Cannonball")
        {
            destroyCannonball();
        }
    }
    
    public void destroyCannonball()
    {
        Destroy(this.GetComponent<Rigidbody>());
        Destroy(this.GetComponent<Collider>());
        this.GetComponent<Renderer>().enabled = false;
        activateEffects();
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
