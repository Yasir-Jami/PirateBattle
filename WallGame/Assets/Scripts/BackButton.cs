using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TouchScript.Gestures;
using System;

public class BackButton : MonoBehaviour
{
    public GameObject HowToMenu;
    public AudioSource audioSource; // Assign your AudioSource component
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

    
     private void tappedHandler(object sender, EventArgs e)
    {
        BBackButton();
        //HideHowToPanel(); // You can call your Play function here or another action
    }
    private void BBackButton()
    {
        Debug.Log("BBackButton called");
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play(); // Play the button sound
            StartCoroutine(DelayedHidePanel(audioSource.clip.length)); // Wait for the audio to finish
        }
        else
        {
            Debug.LogWarning("AudioSource or AudioClip is not assigned!");
            HideHowToPanel(); // If no sound, hide panel immediately
        }
    }
    private IEnumerator DelayedHidePanel(float delay)
    {
        yield return new WaitForSeconds(delay); // Wait for the sound to finish playing
        HideHowToPanel();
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
}
    

