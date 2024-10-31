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
    public Transform smokeTransform;
    public Transform fireTransform;
    public int health;
    public int score;

    // Start is called before the first frame update
    void Start()
    {
        this.health = 3;
        this.score = 0;
        SmokeEffect.Stop();
        FireEffect.Stop();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AddScore(Player player, int score)
    {
        player.score += score;
        //UnityEngine.Debug.Log(this.name + "'s score: " + player.score);
    }

    public void TakeDamage(int health)
    {
        this.health -= 1;
        //UnityEngine.Debug.Log(this.name + "'s health: " + this.health);

        /*
        if (this.health == 2)
        {
            UnityEngine.Debug.Log("Playing smoke effect");
            SmokeEffect.Play();
        }

        if (this.health == 1)
        {
            UnityEngine.Debug.Log("Playing fire effect");
            FireEffect.Play();
        }
        */

        if (this.health < 1) {
            // Collapse all parts and destroy ship
            Destroy(this.gameObject);
        }
    }

    // Detect collisions between the GameObjects with Colliders attached
    void OnCollisionEnter(Collision collision)
    { 
        // Cannonball check
        if (collision.gameObject.tag == "Cannonball" && collision.gameObject.name != this.name)
        {
            UnityEngine.Debug.Log("Name: " + collision.gameObject.name);
            UnityEngine.Debug.Log("Object: " + collision.gameObject.tag);
            TakeDamage(1);
            /*
            smokeTransform.position = new Vector3(collisionPoint.x,
                                                   collisionPoint.y,
                                                   particleSystemTransform.position.z);
            */
            //SmokeEffect.Play();
        }


        // Ram check
        /*
        if (collision.gameObject.tag == "Player" && collision.gameObject.name != this.name)
        {
            TakeDamage(1);
        }
        */
    }
}