using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerData : MonoBehaviour
{
    [SerializeField] private GameObject AddButton;
    [SerializeField] private GameObject Screen;

    private bool isActive = false;

    [SerializeField] private int PlayerNum;

    private string ShipName;

    private Color ShipColor;

    [SerializeField] private TextMeshProUGUI PlayerTitle;
    [SerializeField] private TextMeshProUGUI PlayerShipTitle;
    [SerializeField] private Color PlayerShipColor;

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
    public void SetPlayerColor(Color color)
    {
        ShipColor = color;
    }

    public void SetActive(bool status) 
    {
        isActive = status;
    }

    public void AddPressed() 
    {

    }

}
