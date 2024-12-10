using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System;

public class RemovePlayer : MonoBehaviour
{
    private TapGesture gesture;
    [SerializeField] private PlayerData Player;
    public CanvasSoundManager canvasSoundManager;
    
    public void Play()
        {
        if (canvasSoundManager != null)
        {
            canvasSoundManager.PlayButtonClickSound();
        }
        
        Player.RemovePlayer();
        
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
