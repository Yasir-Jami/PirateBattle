using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    private bool isActive = true;

    private int PlayerNum;

    private string ShipName;

    private Color ShipColor;

    public bool getStatus()
    {
        return isActive;
    }

    //Get the Player Number
    public int GetPlayerNum()
    {
        return PlayerNum;
    }

    //Get the Player Ship Name
    public string GetShipName()
    {
        return ShipName;
    }

    //Get the Player Ship Color
    public Color GetShipColor()
    {
        return ShipColor;
    }

    //Sets the Player Number
    public void SetPlayerNum(int num)
    {
        PlayerNum = num;
    }

    //Sets the Player Ship Name
    public void SetShipName(string name)
    {
        ShipName = name;
    }

    //Sets the Player Ship Color
    public void SetPlayerNum(Color color)
    {
        ShipColor = color;
    }

}
