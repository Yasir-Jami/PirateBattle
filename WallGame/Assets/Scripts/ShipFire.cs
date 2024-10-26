using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System.Diagnostics;
using System;
using System.Net;

public class ShipFire : MonoBehaviour
{
    public float xForce = 100.0f;
    public float yForce = 20.0f;
    public float zForce = 0.0f;
    public Player player;
    private TapGesture gesture;
    public GameObject projectile;
    public Transform projectileStartingPoint;

    private void OnEnable()
    { 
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
        GameObject cannonball = Instantiate(projectile, projectileStartingPoint.transform.position, Quaternion.identity) as GameObject;
        cannonball.GetComponent<Rigidbody>().AddForce(xForce, yForce, zForce, ForceMode.Impulse);
        cannonball.GetComponent<CannonballCollision>().owner = player;
        Destroy(cannonball, 3f);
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