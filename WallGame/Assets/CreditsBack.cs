using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System;

public class CreditsBack : MonoBehaviour
{
    public GameObject CreditsMenu;
    public GameObject CreditsButton;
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
        HideCreditsPanel();
    }

    private void HideCreditsPanel()
    {
        // Play the sound first
        if (canvasSoundManager != null)
        {
            canvasSoundManager.PlayButtonClickSound();
        }

        if (CreditsMenu != null)
        {
            CreditsMenu.SetActive(false);
            CreditsButton.SetActive(true);
            //Debug.Log("Credits Hidden.");
        }
        else
        {
            Debug.LogError("CreditsPanel not assigned!");
        }
    }
}
