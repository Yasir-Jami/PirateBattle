using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TouchScript.Gestures; 
using System.Diagnostics;
using System;

public class Menu : MonoBehaviour
{
    private TapGesture gesture;
    public void Play()
    {
        SceneManager.LoadScene("Menu");
    }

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
            Play();
        }
}
