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
    [SerializeField] TextMeshProUGUI timeSurvived;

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
        timeSurvived.text = player.getTimeSurvived().ToString();
        shipColor.AlterColor(player.getShipColor());
    }

    public void setPlayer(PlayerStats player)
    {
        this.player = player;
    }
}
