using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TouchScript.Gestures;
using System;

public class PlayersData : MonoBehaviour
{
    private TapGesture gesture;

    private List<string> ShipNames = new List<string> {"The Creaking Galleon", "The Raging Shark", "The Tardy Guppy", "The Groggy Barge", "The Ghostly Brig", "The Flying Tuna", "The Mangled Kraken"};
    private List<Color> ShipColors = new List<Color> {new Color(255,0,0), new Color(0,255,0), new Color(0,0,255), new Color(255,255,0), new Color(255, 105, 0), new Color(160, 32, 240), new Color(253, 61, 181)};
    private List<PlayerData> PlayersInfo = new List<PlayerData>();

    [SerializeField] public PlayerData Player1;
    [SerializeField] public PlayerData Player2;
    [SerializeField] public PlayerData Player3;

    //Variables for timer
    public int timerTime;
    [SerializeField] private int startTime;

    // Start is called before the first frame update
    void Start()
    {
        GiveValues(1);
        ActivateTimer(startTime);
    }

    public List<PlayerData> GetPlayersInfo()
    {
        return PlayersInfo;
    }


    public List<Color> getShipColours() {
        return ShipColors;
    }

    public string SwapName(string NameToSwap, int code) 
    {
        if (code == 0) {
            //Debug.Log("ShipName: " + ShipNames[ShipNames.Count-1]);
            string newName = ShipNames[ShipNames.Count-1];
            //Debug.Log("New name: " + newName);
            ShipNames.Insert(0, NameToSwap);
            ShipNames.RemoveAt(ShipNames.Count-1);
            return newName;
        }
        else if (code == 1) {
            string newName = ShipNames[0];
            //Debug.Log(newName);
            ShipNames.Insert(ShipNames.Count, NameToSwap);
            ShipNames.RemoveAt(0);
            return newName;
        }
        return NameToSwap;
    }

    public Color SwapColor(Color ColorToSwap) 
    {
        Color newColor = ShipColors[0];
        //Debug.Log(newColor);
        ShipColors.Insert(ShipColors.Count, ColorToSwap);
        ShipColors.RemoveAt(0);
        return newColor;
    }

    public void GetReturnedValues(string ShipName, Color ShipColor)
    {
        ShipNames.Insert(0, ShipName);
        ShipColors.Insert(0, ShipColor);
    }

    public void GiveValues(int playerID)
    {
        //Debug.Log(playerID);
        if (playerID == 1)
        {
            Player1.InitializePlayer(true, ShipNames[0], ShipColors[0]);
            ShipNames.RemoveAt(0);
            ShipColors.RemoveAt(0);
        }
        else if (playerID == 2)
        {
            Player2.InitializePlayer(true, ShipNames[0], ShipColors[0]);
            ShipNames.RemoveAt(0);
            ShipColors.RemoveAt(0);
        }
        else if (playerID == 3)
        {
            Player3.InitializePlayer(true, ShipNames[0], ShipColors[0]);
            ShipNames.RemoveAt(0);
            ShipColors.RemoveAt(0);
        }
    }

    public void LoadGame()
    {
        if (Player1.getStatus() == true) {
            PlayersInfo.Add(Player1);
        }
        if (Player2.getStatus() == true) {
            PlayersInfo.Add(Player2);
        }
        if (Player3.getStatus() == true) {
            PlayersInfo.Add(Player3);
        }
        bool ready = CheckPlayerStatus();
        if (ready == true) {
            PlayerDataController.players = PlayersInfo;
            SceneManager.LoadScene("MainScene");
        }
        else {
            PlayersInfo.Clear();
        }
    }

    //Checks the ready status of all players in the Players list
    private bool CheckPlayerStatus()
    {
        int readyCount = 0;
        
        //Goes through the current player list
        for (int p = 0; p < PlayersInfo.Count;p++)
        {
            if (PlayersInfo[p].getReady())
            {
                ++readyCount;
            }
        }

        //Returns true if everyone is ready, false if not
        if (readyCount == PlayersInfo.Count)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void ActivateTimer(int startTime)
    {
        timerTime = startTime;
        StartCoroutine(UpdateTimer());
    }

    private IEnumerator UpdateTimer()
    {
        while (timerTime >= 0)
        {
            timerTime--;
            yield return new WaitForSeconds(1f);
        }

        //When timer ends, it returns to main menu
        SceneManager.LoadScene("MainMenu");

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
        resetTimer();
    }

    public void resetTimer()
    {
        timerTime = startTime;
    }

}
