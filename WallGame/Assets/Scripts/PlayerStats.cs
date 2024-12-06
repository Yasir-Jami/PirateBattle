using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats
{
    //Collect Variables from PlayerData
    private int playerId;
    private string shipName;
    private Color shipColor;
    //public Player playerScript = GameObject.Find(this.shipName).GetComponent<Player>();

    //Collect variables from Player Ships in game
    private int score;
    private int shipsSunk;
    private int shipsHit;

    //Constructor
    public PlayerStats(int playerId, string shipName, Color shipColor)
    {
        this.playerId = playerId;
        this.shipName = shipName;
        this.shipColor = shipColor;
    }

    //Sets score value
    public void setScore(int score)
    {
        this.score = score;
    }

    //Sets shipsSunk value
    public void setShipsSunk(int shipsSunk)
    {
        this.shipsSunk = shipsSunk;
    }

    //Sets ships hit value
    public void setShipsHit(int shipsHit)
    {
        this.shipsHit = shipsHit;
    }

    //Gets playerNum
    public int getPlayerId()
    {
        return playerId;
    }

    //Gets the name of the player ship
    public string getShipName()
    {
        return shipName;
    }

    //Gets the color of the player ship
    public Color getShipColor()
    {
        return shipColor;
    }

    //Gets the score of the player
    public int getScore()
    {
        return this.score;
    }

    //Gets the shipsSunk value
    public int getShipsSunk()
    {
        return this.shipsSunk;
    }

    //Gets the number of ships hit by the player
    public int getShipsHit()
    {
        return this.shipsHit;
    }
}
