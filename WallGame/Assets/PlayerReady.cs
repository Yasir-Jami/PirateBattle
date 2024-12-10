using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TouchScript.Gestures;
using System;

public class PlayerReady : MonoBehaviour
{
    [SerializeField] private PlayerData player;
    public CanvasSoundManager canvasSoundManager;

    //Buttons for Player to ready up
    public GameObject Ready;
    public GameObject NotReady;

    //Indicators for player ready status
    public GameObject ReadyIndicator;
    public GameObject NotReadyIndicator;

    //For enabling or disabling playerDisplay elements
    public GameObject LeftButton;
    public GameObject RightButton;
    public GameObject RemovePlayer;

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

    public void ManageButtons()
    {
        // Play the sound first
        if (canvasSoundManager != null)
        {
            canvasSoundManager.PlayButtonClickSound();
        }

        if (Ready.activeSelf)
        {
            Ready.SetActive(false);
            NotReady.SetActive(true);
            
            NotReadyIndicator.SetActive(false);
            ReadyIndicator.SetActive(true);

            //Null Check
            if (RemovePlayer)
            {
                RemovePlayer.SetActive(false);
            }

            //Disables player edit buttons
            LeftButton.SetActive(false);
            RightButton.SetActive(false);

            player.SetReady(true);
        }

        else if (!Ready.activeSelf)
        {
            NotReady.SetActive(false);
            Ready.SetActive(true);

            ReadyIndicator.SetActive(false);
            NotReadyIndicator.SetActive(true);

            //Null Check
            if (RemovePlayer)
            {
                RemovePlayer.SetActive(true);
            }

            //Enables player edit buttons
            LeftButton.SetActive(true);
            RightButton.SetActive(true);

            player.SetReady(false);
        }

        else
        {
            Debug.LogError("Not Working!");
        }
    }
     private void tappedHandler(object sender, EventArgs e)
    {
        ManageButtons(); // You can call your Play function here or another action
    }
}
