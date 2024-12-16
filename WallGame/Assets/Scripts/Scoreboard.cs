using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scoreboard : MonoBehaviour
{
    private GameObject[] Players;
    private List<PlayerData> PlayerList = new List<PlayerData>();
    private List<PlayerStats> GlobalPlayerStats = new List<PlayerStats>();

    public PlayerStats player1;
    public PlayerStats player2;
    public PlayerStats player3;

    [SerializeField] public GameObject player1Display;
    [SerializeField] public GameObject player2Display;
    [SerializeField] public GameObject player3Display;
    public GameObject[] playerDisplays;

    public void Start()
    {
        playerDisplays = new GameObject[] {player1Display, player2Display, player3Display};
        PlayerList = PlayerDataController.players;
        GlobalPlayerStats = GameController.getPlayerStats();
        //Debug.Log(PlayerList.Count);
        Initialize();
    }

    // Displays stats of a player
    public void displayStats(int index)
    {
        
        if (GlobalPlayerStats[index] != null)
        {
            playerDisplays[index].SetActive(true);
            PlayerStatsDisplay target = playerDisplays[index].GetComponent<PlayerStatsDisplay>();
            target.setPlayer(GlobalPlayerStats[index]);
            target.loadStats();
        }
    }

    public void Initialize()
    {
        for (int d = 0;d < PlayerList.Count;d++) {
            PlayerData target = PlayerList[d];
            displayStats(d);
        }
    }
}
