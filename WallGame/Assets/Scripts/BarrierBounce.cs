using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarrierBounce : MonoBehaviour
{
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Player player = collision.gameObject.GetComponent<Player>();
            //Debug.Log("Player hit barrier: " + player);
            if (!player.GetComponent<Rigidbody>().isKinematic)
            {
                player.Bounce(-collision.GetContact(0).normal);
            }
        } 

        if (collision.gameObject.tag == "Bot")
        {
            BoatFSM bot = collision.gameObject.GetComponent<BoatFSM>();
            //Debug.Log("Bot hit Barrier: " + bot);
            if (!bot.GetComponent<Rigidbody>().isKinematic)
            {
                bot.Bounce(-collision.GetContact(0).normal);
            }
        }
    }
}
