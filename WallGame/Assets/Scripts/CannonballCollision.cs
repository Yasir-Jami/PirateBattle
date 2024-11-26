using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class CannonballCollision : MonoBehaviour
{
    public Player owner;
    public ParticleSystem CannonballExplosionEffect;

    // Start is called before the first frame update
    void Start()
    {
        CannonballExplosionEffect.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        // Same behavior for hitting a player or bot
        if (collision.gameObject.tag == "Player" || collision.gameObject.tag == "Bot")
        {
            if (collision != null && owner != null) {
                // Check if it hits a player besides own ship
                if (collision.gameObject.name != owner.name)
                {
                    owner.GetComponent<Player>().AddScore(owner, 1);
                    destroyCannonball();
                }
            }
        }

        // Explode on terrain
        else if (collision.gameObject.tag == "Terrain")
        {
            destroyCannonball();
        }
    }
    
    void destroyCannonball()
    {
        CannonballExplosionEffect.Play();
        this.GetComponent<Renderer>().enabled = !GetComponent<Renderer>().enabled;
        Destroy(this.GetComponent<Rigidbody>());
        Destroy(this.gameObject, 0.50f);
    }

}
