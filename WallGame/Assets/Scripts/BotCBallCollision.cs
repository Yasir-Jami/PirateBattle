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
        if (collision.gameObject.name != "Water" || collision.gameObject.tag != "BotCannonBall" || collision.gameObject.tag != "Cannonball")
        {
            destroyCannonball();
        }
    }
    
    //Destroys the cannonball
    void destroyCannonball()
    {
        Destroy(this.GetComponent<Rigidbody>());
        Destroy(this.GetComponent<Collider>());
        this.GetComponent<Renderer>().enabled = false;
        activateEffects();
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
