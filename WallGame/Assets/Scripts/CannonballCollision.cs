using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonballCollision : MonoBehaviour
{
    public Player owner;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            // Check if it hits a player besides own ship
            if (collision.gameObject.name != owner.name)
            {
                owner.GetComponent<Player>().AddScore(owner, 1);
                Destroy(this.gameObject, 0.02f);
            }
        }
    }
}
