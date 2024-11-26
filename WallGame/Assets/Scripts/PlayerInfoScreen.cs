using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

//Displays the Player info and methods for changing values
public class PlayerInfoScreen : MonoBehaviour
{
    [SerializeField] private PlayerData PlayerData;

    [SerializeField] private TextMeshProUGUI PlayerTitle;
    [SerializeField] private TextMeshProUGUI PlayerShipTitle;
    [SerializeField] private Image PlayerShipColor;

    [SerializeField] private ColourChange Ship;

    public void UpdateData()
    {
        PlayerTitle.text = "Player " + PlayerData.GetPlayerNum();
        PlayerShipTitle.text = PlayerData.GetShipName();
        //Debug.Log(PlayerData.GetShipName());
        //Debug.Log(PlayerData.GetShipColor());
        UpdateColor();
    }

    public void UpdateName()
    {
        PlayerShipTitle.text = PlayerData.GetShipName();
    }

    public void UpdateColor()
    {
        PlayerShipColor.GetComponent<Image>().color = PlayerData.GetShipColor();
        Color shipColor = PlayerData.GetShipColor();
        //Debug.Log("R: " + shipColor.r + " G: " + shipColor.g + " B: " + shipColor.b);

        if (shipColor.r == 255 && shipColor.g == 0 && shipColor.b == 0)
        {
            Ship.SetColour("Red");
        }

        if (shipColor.r == 0 && shipColor.g == 255 && shipColor.b == 0)
        {
            Ship.SetColour("Green");
        }

        if (shipColor.r == 0 && shipColor.g == 0 && shipColor.b == 255)
        {
            Ship.SetColour("Blue");
        }

        if (shipColor.r == 255 && shipColor.g == 255 && shipColor.b == 0)
        {
            Ship.SetColour("Yellow");
        }

        if (shipColor.r == 255 && shipColor.g == 165 && shipColor.b == 0)
        {
            Ship.SetColour("Orange");
        }
    }

}
