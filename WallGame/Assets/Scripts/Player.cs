using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Player : MonoBehaviour
{
    public int health;
    public int score;

    // Start is called before the first frame update
    void Start()
    {
        this.health = 3;
        this.score = 0;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AddScore(Player player, int score)
    {
        player.score += score;
        UnityEngine.Debug.Log("Current score: " + player.score);
    }

    public void TakeDamage(int health)
    {
        this.health -= 1;
        UnityEngine.Debug.Log("Current health: " + this.health);
    }

    // Detect collisions between the GameObjects with Colliders attached
    void OnCollisionEnter(Collision collision)
    {
        //UnityEngine.Debug.Log(collision.gameObject.transform.parent);
        // Cannonball check
        if (collision.gameObject.tag == "Cannonball" && collision.gameObject.name != this.name)
        {
            TakeDamage(1);
        }

        // Ram check
        if (collision.gameObject.tag == "Hull" && collision.gameObject.name != this.name)
        {
            TakeDamage(1);
        }
    }
}