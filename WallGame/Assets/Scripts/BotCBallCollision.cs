using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotCBallCollision : MonoBehaviour
{
    public BoatFSM owner;

    //Multiple Particle effects
    public ParticleSystem Spark;
    public ParticleSystem Flash;
    public ParticleSystem Fire;
    public ParticleSystem Smoke;

    // Start is called before the first frame update
    void Start()
    {

    }

    //Checks collision of the cannonball
    void OnCollisionEnter(Collision collision)
    {
        // Same behavior for hitting a player or bot
        if (collision.gameObject.tag == "Player" || collision.gameObject.tag == "Bot")
        {
            if (collision != null && owner != null) {
                /*
                // Check if it hits a player besides own ship
                if (collision.gameObject.name != owner.name)
                {
                    destroyCannonball();
                }*/
                if (collision.gameObject.transform != owner.transform)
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
    
    //Destroys the cannonball
    void destroyCannonball()
    {
        activateEffects();
        this.GetComponent<Renderer>().enabled = !GetComponent<Renderer>().enabled;
        Destroy(this.GetComponent<Rigidbody>());
        Destroy(this.gameObject, 0.50f);
    }

    //Sets the owner of the cannonball
    public void setOwner(BoatFSM owner) {
        this.owner = owner;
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
