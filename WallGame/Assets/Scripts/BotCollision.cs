using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotCollision : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Bot")
        {
            Debug.Log("Bot Enter");
            
            //otherRB.AddExplosionForce(50, other.transform, 5);
        }
        if (other.transform.tag == "Player")
        {
            Debug.Log("Player Enter");
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.transform.tag == "Bot")
        {
            //Debug.Log("Bot Stay");
        }
        if (other.transform.tag == "Player")
        {
            //Debug.Log("Player Stay");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.transform.tag == "Bot")
        {
            Debug.Log("Bot Exit");
        }
        if (other.transform.tag == "Player")
        {
            Debug.Log("Player Exit");
        }
    }
}
