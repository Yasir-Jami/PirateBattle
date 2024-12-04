using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarrierBounce : MonoBehaviour
{
    public void OnCollisionEnter(Collision collision)
    {
       if (collision.transform.tag == "Player")
       {
        Player player = collision.gameObject.GetComponent<Player>();
        Debug.Log("Player hit barrier: " + player);
       } 
    }
}
