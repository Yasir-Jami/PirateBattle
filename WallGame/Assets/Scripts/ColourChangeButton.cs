using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System;

public class ColourChangeButton : MonoBehaviour
{
    private TapGesture gesture;
    public CanvasSoundManager canvasSoundManager;
    [SerializeField] private PlayerData Player;
    public void Play()
    {
        // Play the sound first
        if (canvasSoundManager != null)
        {
            canvasSoundManager.PlayButtonClickSound();
        }
        
        if (!Player.getReady())
        {
            Player.ChangeColor();
        }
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
