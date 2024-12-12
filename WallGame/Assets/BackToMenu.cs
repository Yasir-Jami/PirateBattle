using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TouchScript.Gestures;
using System;

public class BackToMenu : MonoBehaviour
{
    private TapGesture gesture;
    public SoundManager soundManager;
    
    // Start is called before the first frame update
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

    private void Execute()
    {
        if (soundManager != null)
        {
            soundManager.PlayButtonClickSound();
        }

        SceneManager.LoadScene("MainMenu");
    }

    private void tappedHandler(object sender, EventArgs e)
    {
        Execute(); // You can call your Play function here or another action
    }
}
