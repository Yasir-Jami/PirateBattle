using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System.Diagnostics;
using System;
using System.Net;
using System.Collections.Specialized;

public class ShipFire : MonoBehaviour
{
    public float xForce = 0.0f;
    public float yForce = 0.0f;
    public float zForce = 300.0f;
    public Player player;
    private TapGesture gesture;
    public GameObject projectile;
    public ParticleSystem cannonballExplosionEffect;
    public Transform rightCannonPoint;
    public Transform leftCannonPoint;
    private float cooldown = 1.0f;
    private float lastPressTime = 0f;
    private bool firedRecently = false;
    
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
        if (!firedRecently)
        {
            fireCannon();
        }
    }

    private void fireCannon()
    {
        lastPressTime = Time.time;
        firedRecently = true;
        // Spawn cannonballs
        GameObject rightCannonball = Instantiate(projectile, rightCannonPoint.transform.position, Quaternion.identity) as GameObject;
        GameObject leftCannonball = Instantiate(projectile, leftCannonPoint.transform.position, Quaternion.identity) as GameObject;
        
        // Set owner of cannonballs
        rightCannonball.GetComponent<CannonballCollision>().owner = player;
        leftCannonball.GetComponent<CannonballCollision>().owner = player;
        rightCannonball.GetComponent<CannonballCollision>().CannonballExplosionEffect = cannonballExplosionEffect;
        leftCannonball.GetComponent<CannonballCollision>().CannonballExplosionEffect = cannonballExplosionEffect;

        // Shoot cannonballs
        rightCannonball.GetComponent<Rigidbody>().velocity = transform.right * -zForce;
        leftCannonball.GetComponent<Rigidbody>().velocity = transform.right * zForce;

        // Destroy cannonballs after x seconds
        Destroy(rightCannonball, 3f);
        Destroy(leftCannonball, 3f);
    }

    // Check if player can fire
    private bool getFiringCooldown()
    {
        if (firedRecently)
        {
            float currentTime = Time.time;
            float diffSecs = currentTime - lastPressTime;
            if (diffSecs >= cooldown)
            {
                return firedRecently = false;
            }
        }
        return firedRecently;
    }

    // Start is called before the first frame update
    void Start()
    {
        cannonballExplosionEffect.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        // Check only if flag is true
        if (firedRecently) {
            firedRecently = getFiringCooldown();
        }
    }
}