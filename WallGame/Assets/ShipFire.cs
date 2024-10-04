using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System.Diagnostics;
using System;

    public class ShipFire : MonoBehaviour
    {
        public float xForce = 100.0f;
        public float yForce = 20.0f;
        public float zForce = 0.0f;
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
            UnityEngine.Debug.Log("Fire!");
            GameObject cannonball = Instantiate(projectile, projectileStartingPoint.transform.position, Quaternion.identity) as GameObject;
            //cannonball.GetComponent<Rigidbody>().AddForce(transform.forward * forceMultiplier);
            cannonball.GetComponent<Rigidbody>().AddForce(xForce, yForce, zForce, ForceMode.Impulse);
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