using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using TouchScript.Gestures;
using System;



public class ShipFire : MonoBehaviour
{
    public Player player;
    [Header("Force Settings")]
    public float xForce = 0.0f;
    public float yForce = 0.0f;
    public float zForce = 300.0f;
    //private TapGesture tapGesture;
    [Header("Cannon Settings")]
    public GameObject projectile;
    public Transform rightCannonPoint;
    public Transform leftCannonPoint;
    public AudioSource cannonFireSound;
    public AudioClip[] cannonFireClips;
    public ParticleSystem rightCannonFireEffect;
    public ParticleSystem leftCannonFireEffect;
    private float cooldown = 1.0f;
    //private float lastPressTime = 0f;
    //private bool firedRecently = false;

    [Header("Shooting")]
    //Cannonball shooting rate
    public float shootRate = 3.0f;
    public bool isShooting = false;

/*    
    private void OnEnable()
    {
        tapGesture = GetComponent<TapGesture>();
        tapGesture.Tapped += tappedHandler;
    }

    private void OnDisable()
    {
        tapGesture.Tapped -= tappedHandler;
    }

    private void tappedHandler(object sender, EventArgs e)
    {
        if (!firedRecently)
        {
            fireCannon();
        }
    }
*/
    private void fireCannon()
    {
        //lastPressTime = Time.time;
        //firedRecently = true;

        if (cannonFireSound != null)
        {
            AudioClip randomCannonFireClip = cannonFireClips[UnityEngine.Random.Range(0, cannonFireClips.Length)];
            cannonFireSound.clip = randomCannonFireClip;
            cannonFireSound.Play();
        }

        // Spawn cannonballs
        GameObject rightCannonball = Instantiate(projectile, rightCannonPoint.transform.position, Quaternion.identity) as GameObject;
        GameObject leftCannonball = Instantiate(projectile, leftCannonPoint.transform.position, Quaternion.identity) as GameObject;

        // Set owner of cannonballs
        rightCannonball.GetComponent<CannonballCollision>().owner = player;
        leftCannonball.GetComponent<CannonballCollision>().owner = player;

        // Shoot cannonballs
        rightCannonball.GetComponent<Rigidbody>().velocity = transform.right * -zForce;
        leftCannonball.GetComponent<Rigidbody>().velocity = transform.right * zForce;

        // Play shooting effect
        leftCannonFireEffect.Play();
        rightCannonFireEffect.Play();

        // Destroy cannonballs after x seconds
        Destroy(rightCannonball, 2.0f);
        Destroy(leftCannonball, 2.0f);
    }

    /*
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
    */

    // Update is called once per frame
    void Update()
    {
        /*
        // Check only if flag is true
        if (firedRecently) {
            firedRecently = getFiringCooldown();
        }*/

    }

    //Enables the interval firing
    public void EnableFiring()
    {
        InvokeRepeating("fireCannon", shootRate, shootRate);
        isShooting = true;
    }

    //Disables the interval firing
    public void DisableFiring()
    {
        CancelInvoke("fireCannon");
        isShooting = false;
    }
}