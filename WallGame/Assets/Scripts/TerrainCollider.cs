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
            Debug.Log("Collision at y: " + collision.transform.position);
            Rigidbody other = collision.rigidbody;
            //other.AddExplosionForce(force, collision.contacts[0].point, 5);
        }
    }
}
