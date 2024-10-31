using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System.Diagnostics;
using System;
using System.Net;

public class ShipFire : MonoBehaviour
{
    public float xForce = 0.0f;
    public float yForce = 0.0f;
    public float zForce = 0.0f;
    public Player player;
    private TapGesture gesture;
    public GameObject projectile;
    public Transform rightCannonPoint;
    public Transform leftCannonPoint;
    private int lastClickTime;

    private void OnEnable()
    {
        /*
        if (lastClickTime > 0.5)
        {
            //lastClickTime = Time.time; // Store last click time for delay
            GetComponent<TapGesture>().Tapped += tappedHandler;
        }
        else
        {
            return;
        }
        */
        GetComponent<TapGesture>().Tapped += tappedHandler;
    }

    private void OnDisable()
    {
        GetComponent<TapGesture>().Tapped -= tappedHandler;
    }

    private void tappedHandler(object sender, EventArgs e)
    {
        fireCannon();
    }

    private void fireCannon()
    {
        // Spawn cannonballs
        GameObject rightCannonball = Instantiate(projectile, rightCannonPoint.transform.position, Quaternion.identity) as GameObject;
        GameObject leftCannonball = Instantiate(projectile, leftCannonPoint.transform.position, Quaternion.identity) as GameObject;
        // Set owner of cannonballs
        rightCannonball.GetComponent<CannonballCollision>().owner = player;
        leftCannonball.GetComponent<CannonballCollision>().owner = player;
        // Shoot cannonballs
        rightCannonball.GetComponent<Rigidbody>().AddForce(xForce, yForce, zForce, ForceMode.Impulse);
        leftCannonball.GetComponent<Rigidbody>().AddForce(xForce, yForce, -zForce, ForceMode.Impulse);
        
        // Destroy cannonballs after x seconds
        Destroy(rightCannonball, 3f);
        Destroy(leftCannonball, 3f);
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    { 

    }
}