using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    //Load GameObjects for game
    public GameObject GameStartScreen;
    public GameObject GamePlayScreen;
    public GameObject GameOverScreen;

    //Load HUD Scripts
    public GameStartScript GameStartScript;
    public PrimaryGameScript PrimaryGameScript;
    public GameOverScript GameOverScript;
    
    //Declares NPC and List of NPCs in game
    public GameObject[] NPCs;
    public GameObject[] Players;
    public BoatFSM BoatFSM;
    private List<PlayerData> PlayerList = new List<PlayerData>();
    public static List<PlayerStats> GlobalPlayerStats = new List<PlayerStats>();

    // Start is called before the first frame update
    void Start()
    {
        resetPlayerStats();
        NPCs = GameObject.FindGameObjectsWithTag("Bot");
        Players = GameObject.FindGameObjectsWithTag("Player");
        PlayerList = PlayerDataController.players;

        // Initialize player stats
        for (int i = 0; i < PlayerList.Count; i++)
        {
            GlobalPlayerStats.Add(
                new PlayerStats(PlayerList[i].GetPlayerNum(), 
                PlayerList[i].GetShipName(), 
                PlayerList[i].GetShipColor())
                );
        }

        //Debug.Log(NPCs[0].GetComponent<BoatFSM>());
        PauseBots();
        GameStartScreen.SetActive(true);
        GameStartScript.StartScript();
        GamePlayScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        //Time.timeScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(GameStartScreen.activeSelf);
        //Debug.Log(GamePlayScreen.activeSelf);
        //Debug.Log(GameOverScreen.activeSelf);
        NPCs = GameObject.FindGameObjectsWithTag("Bot");
        Players = GameObject.FindGameObjectsWithTag("Player");

        // Constantly track score for each player
        for (int i = 0; i < Players.Length; i++)
        {
            int statsIndex = GlobalPlayerStats.FindIndex(stats => stats.getShipName() == Players[i].name);
            GlobalPlayerStats[statsIndex].setShipsHit(Players[i].GetComponent<Player>().shipsHit);
            GlobalPlayerStats[statsIndex].setShipsSunk(Players[i].GetComponent<Player>().shipsSunk);
            GlobalPlayerStats[statsIndex].setScore(Players[i].GetComponent<Player>().score);
        }

        if (GameStartScreen.activeSelf == true && GameStartScript.remaining == -2)
        {
            GameStartScreen.SetActive(false);
            GamePlayScreen.SetActive(true);
            PrimaryGameScript.StartScript();
            EnablePlayerFiring();
            PlayBots();
        }
        if ((GamePlayScreen.activeSelf == true && PrimaryGameScript.remaining == -2) || (GamePlayScreen.activeSelf == true && Players.Length == 0))
        {
            DisablePlayerFiring();
            DisablePlayerMovement();
            PauseBots();
            GamePlayScreen.SetActive(false);
            GameOverScreen.SetActive(true);
            GameOverScript.StartScript();
        }
    }

    private void PauseBots() {
        NPCs = GameObject.FindGameObjectsWithTag("Bot");
        for (int b = 0;b < NPCs.Length;b++)
        {
            NPCs[b].GetComponent<BoatFSM>().SetNone();
        }
    }

    private void PlayBots() {
        for (int b = 0;b < NPCs.Length;b++)
        {
            NPCs[b].GetComponent<BoatFSM>().SetPatrol();
        }
    }

    private void updateScores()
    {
        for (int p = 0;p < Players.Length;p++)
        {
            Player targetPlayer = Players[p].GetComponent<Player>();

        }
    }

    public static List<PlayerStats> getPlayerStats()
    {
        return GlobalPlayerStats;
    }

    public static void resetPlayerStats()
    {
        GlobalPlayerStats = new List<PlayerStats>();
    }

    private void DisplayScores()
    {

    }

    private void EnablePlayerFiring()
    {
        for (int i = 0;i < Players.Length;i++)
        {
            Players[i].GetComponent<Player>().firingMechanism.EnableFiring();
        }
    }

    private void DisablePlayerFiring()
    {
        for (int i = 0;i < Players.Length;i++)
        {
            Players[i].GetComponent<Player>().firingMechanism.DisableFiring();
        }
    }

    private void DisablePlayerMovement()
    {
        for (int i = 0;i < Players.Length;i++)
        {
            Destroy(Players[i].GetComponent<Movement>());
        }
    }
}
