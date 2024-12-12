using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStatsDisplay : MonoBehaviour
{
    private PlayerStats player;
    [SerializeField] private ColourChange shipColor;

    [SerializeField] TextMeshProUGUI playerNum;
    [SerializeField] TextMeshProUGUI shipName;
    [SerializeField] TextMeshProUGUI shipsSunk;
    [SerializeField] TextMeshProUGUI shipsHit;
    [SerializeField] TextMeshProUGUI finalScore;

    public void Start() 
    {
        if (player != null) {
            loadStats();
        }
    }

    public void loadStats()
    {
        playerNum.text = player.getPlayerId().ToString();
        shipName.text = player.getShipName();
        shipsSunk.text = player.getShipsSunk().ToString();
        shipsHit.text = player.getShipsHit().ToString();
        finalScore.text = player.getScore().ToString();
        shipColor.AlterColor(player.getShipColor());
    }

    public void setPlayer(PlayerStats player)
    {
        this.player = player;
    }
}
