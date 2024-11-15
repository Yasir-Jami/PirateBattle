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
        if (HowToMenu != null)
        {
            HowToMenu.SetActive(false);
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
    

