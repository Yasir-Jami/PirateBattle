using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scoreboard : MonoBehaviour
{
    private GameObject[] Players;
    private List<PlayerData> PlayerList = new List<PlayerData>();

    public PlayerStats player1;
    public PlayerStats player2;
    public PlayerStats player3;
    public PlayerStats[] playerStats;

    [SerializeField] public GameObject player1Display;
    [SerializeField] public GameObject player2Display;
    [SerializeField] public GameObject player3Display;
    public GameObject[] playerDisplays;

    public void Start()
    {
        playerStats = new PlayerStats[] {player1, player2, player3};
        playerDisplays = new GameObject[] {player1Display, player2Display, player3Display};
        PlayerList = PlayerDataController.players;
        Debug.Log(PlayerList.Count);
        Initialize();
    }

    // Displays stats of a player
    public void displayStats(int index)
    {
        Debug.Log("Player: " + playerStats[index]);
        if (playerStats[index] != null)
        {
            playerDisplays[index].SetActive(true);
            PlayerStatsDisplay target = playerDisplays[index].GetComponent<PlayerStatsDisplay>();
            target.setPlayer(playerStats[index]);
            target.loadStats();
        }
    }

    public void Initialize()
    {
        for (int d = 0;d < PlayerList.Count;d++) {
            PlayerData target = PlayerList[d];
            playerStats[d] = new PlayerStats(target.GetPlayerNum(), target.GetShipName(), target.GetShipColor());
            displayStats(d);
        }
    }
}
