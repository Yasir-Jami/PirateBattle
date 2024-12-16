using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System;

public class CreditsButton : MonoBehaviour
{
    public GameObject CreditsMenu;
    public GameObject CreditButton;
    public GameObject HowToMenu;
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
    private void tappedHandler(object sender, EventArgs e)
    {
        ShowCreditsPanel();
    }

    private void ShowCreditsPanel()
    {
        // Play the sound first
        if (canvasSoundManager != null)
        {
            canvasSoundManager.PlayButtonClickSound();
        }

        if (CreditsMenu != null && HowToMenu.activeSelf == false)
        {
            CreditsMenu.SetActive(true);
            CreditButton.SetActive(false);
            //Debug.Log("Credits Shown.");
        }
        else
        {
            Debug.LogError("CreditsPanel not assigned!");
        }
    }

}
