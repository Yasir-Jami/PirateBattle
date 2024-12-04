using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System;

public class RemovePlayer : MonoBehaviour
{
    private TapGesture gesture;
    [SerializeField] private PlayerData Player;
    [SerializeField] private AudioSource buttonSound; // Reference to the button sound
    [SerializeField] private float delayBeforeAction = 0.3f; // Fallback delay duration if no sound is assigned
    public void Play()
    {
        StartCoroutine(PlaySoundAndRemovePlayer());
    }

    private IEnumerator PlaySoundAndRemovePlayer()
    {
        if (buttonSound != null)
        {
            buttonSound.Play(); // Play the sound
            yield return new WaitForSeconds(buttonSound.clip.length); // Wait for the sound to finish
        }
        else
        {
            Debug.LogWarning("Button sound not assigned!");
            yield return new WaitForSeconds(delayBeforeAction); // Fallback delay
        }

        Player.RemovePlayer(); // Proceed with removing the player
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
