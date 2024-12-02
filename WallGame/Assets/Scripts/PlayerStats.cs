using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats
{
    //Collect Variables from PlayerData
    private int playerId;
    private string shipName;
    private Color shipColor;

    //Collect variables from Player Ships in game
    private int score;
    private int shipsSunk;
    private int timeSurvived;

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

    //Sets Time Survived value
    public void setTimeSurvived(int timeSurvived)
    {
        this.timeSurvived = timeSurvived;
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
        return score;
    }

    //Gets the shipsSunk value
    public int getShipsSunk()
    {
        return shipsSunk;
    }

    //Gets the time survived of the player
    public int getTimeSurvived()
    {
        return this.timeSurvived;
    }
}
