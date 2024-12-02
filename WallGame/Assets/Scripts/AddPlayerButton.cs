using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System;

public class AddPlayerButton : MonoBehaviour
{
    private TapGesture gesture;
    [SerializeField] private PlayerData Player;
    [SerializeField] private AudioSource buttonSound; // Reference to the button sound
    [SerializeField] private float delayBeforeAction = 1.0f; // Delay duration if no sound or extra wait time is needed
    public void Play()
    {
        StartCoroutine(PlaySoundAndAddPlayer());
    }

    private IEnumerator PlaySoundAndAddPlayer()
    {
        if (buttonSound != null)
        {
            buttonSound.Play(); // Play the button sound
            yield return new WaitForSeconds(buttonSound.clip.length); // Wait for the sound to finish
        }
        else
        {
            Debug.LogWarning("Button sound not assigned!");
            yield return new WaitForSeconds(delayBeforeAction); // Default delay
        }

        Player.AddPlayer(); // Proceed with adding the player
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
