using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TouchScript.Gestures;
using System;

public class ReadyButton : MonoBehaviour
{
    private TapGesture gesture;
    [SerializeField] private PlayersData Game;
    [SerializeField] private AudioSource buttonSound; // Reference to the button sound
    [SerializeField] private float delayBeforeSceneLoad = 1.0f; // Delay duration
    public void Play()
    {
        StartCoroutine(PlaySoundAndLoadGame()); ;
    }

    private IEnumerator PlaySoundAndLoadGame()
    {
        if (buttonSound != null)
        {
            buttonSound.Play(); // Play the sound
            yield return new WaitForSeconds(buttonSound.clip.length); // Wait for the sound to finish
        }
        else
        {
            Debug.LogWarning("Button sound not assigned!");
            yield return new WaitForSeconds(delayBeforeSceneLoad); // Default delay if no sound is assigned
        }

        Game.LoadGame(); // Proceed to the next scene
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
