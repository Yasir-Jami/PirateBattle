using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TouchScript.Gestures;
using System;

public class ShootNext : MonoBehaviour
{
    
    public GameObject HowToShoot;
    public GameObject HowToWin;
    private TapGesture gesture;

    public CanvasSoundManager canvasSoundManager;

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

    public void HideHowToPanel()
    {
        if (canvasSoundManager != null)
        {
            canvasSoundManager.PlayButtonClickSound();
        }

        if (HowToShoot != null)
        {
            HowToShoot.SetActive(false);
            HowToWin.SetActive(true);
        }
        else
        {
            Debug.LogError("How To panel is not assigned!");
        }
    }
     private void tappedHandler(object sender, EventArgs e)
    {
        HideHowToPanel(); // You can call your Play function here or another action
    }
}

