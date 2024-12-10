using UnityEngine;

public class CanvasSoundManager : MonoBehaviour
{
    public SoundManager soundManager; // Reference to the SoundManager

    public void PlayButtonClickSound()
    {
        if (soundManager != null)
        {
            soundManager.PlayButtonClickSound();
        }
        else
        {
            Debug.LogError("SoundManager is not assigned!");
        }
    }
}

