using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TouchScript.Gestures;
using System;

public class BackButton : MonoBehaviour
{
    public GameObject HowToMenu;
    private TapGesture gesture;
    public CanvasSoundManager canvasSoundManager;
    public GameObject HowToMove;
    public GameObject HowToShoot;
    public GameObject HowToWin;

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
    private void tappedHandler(object sender, EventArgs e)
    {
        HideHowToPanel();
    }

    
    public void HideHowToPanel()
    {
        // Play the sound first
        if (canvasSoundManager != null)
        {
            canvasSoundManager.PlayButtonClickSound();
        }

        if (HowToMenu != null)
        {
            HowToMenu.SetActive(false);
            HowToMove.SetActive(false);
            HowToShoot.SetActive(false);
            HowToWin.SetActive(false);
            //Debug.Log("HowToMenu hidden.");
        }
        else
        {
            Debug.LogError("HowToMenu is not assigned!");
        }
    }
}
    

