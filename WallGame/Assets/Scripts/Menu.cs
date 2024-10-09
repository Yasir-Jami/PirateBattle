using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TouchScript.Gestures;
using System;

public class Menu : MonoBehaviour
{
    private TapGesture gesture;
    public void Play()
    {
        SceneManager.LoadScene("MainScene");
    }

    private void OnEnable()
    {
        gesture = GetComponent<TapGesture>();
        if (gesture != null)
        {
            gesture.Tapped += tappedHandler;
        }
        else
        {
            Debug.LogError("TapGesture component not found!");
        }
    }

    private void OnDisable()
    {
        if (gesture != null)
        {
            gesture.Tapped -= tappedHandler;
        }
    }

    private void tappedHandler(object sender, EventArgs e)
        {
            Play();
        }
}
