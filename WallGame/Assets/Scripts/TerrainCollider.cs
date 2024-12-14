using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainCollider : MonoBehaviour
{
    [SerializeField] float force;

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("Collision" + collision.transform.tag);
        if (collision.transform.tag == "Player" || collision.transform.tag == "Bot")
        {
            //Debug.Log("Collision at y: " + collision.transform.position);
            collisionManager(collision);
        }
    }

    //Manages collision with ships
    private void collisionManager(Collision collision)
    {
        if (collision.transform.tag == "Player")
        {
            Player p = collision.gameObject.GetComponent<Player>();
            p.Bounce(-collision.GetContact(0).normal);
        }
        
        if (collision.transform.tag == "Bot")
        {
            BoatFSM b = collision.gameObject.GetComponent<BoatFSM>();
            b.Bounce(-collision.GetContact(0).normal);
        }
    }
}
