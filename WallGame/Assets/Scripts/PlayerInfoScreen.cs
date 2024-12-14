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

    public Material Blue;    
    public Material Red;     
    public Material Green; 
    public Material Orange;
    public Material Yellow;
    public Material Purple;
    public Material Magenta;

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
        //PlayerShipColor.GetComponent<Image>().color = PlayerData.GetShipColor();
        Color shipColor = PlayerData.GetShipColor();
        //Debug.Log("R: " + shipColor.r + " G: " + shipColor.g + " B: " + shipColor.b);

        Ship.AlterColor(shipColor);
        if (shipColor.r == 255 && shipColor.g == 0 && shipColor.b == 0)
        {
            PlayerShipColor.GetComponent<Image>().material = Red;
        }

        if (shipColor.r == 0 && shipColor.g == 255 && shipColor.b == 0)
        {
            PlayerShipColor.GetComponent<Image>().material = Green;
        }

        if (shipColor.r == 0 && shipColor.g == 0 && shipColor.b == 255)
        {
            PlayerShipColor.GetComponent<Image>().material = Blue;
        }

        if (shipColor.r == 255 && shipColor.g == 255 && shipColor.b == 0)
        {
            PlayerShipColor.GetComponent<Image>().material = Yellow;
        }

        if (shipColor.r == 255 && shipColor.g == 105 && shipColor.b == 0)
        {
            PlayerShipColor.GetComponent<Image>().material = Orange;
        }

        if (shipColor.r == 160 && shipColor.g == 32 && shipColor.b == 240)
        {
            PlayerShipColor.GetComponent<Image>().material = Purple;
        }

        if (shipColor.r == 253 && shipColor.g == 61 && shipColor.b == 181)
        {
            PlayerShipColor.GetComponent<Image>().material = Magenta;
        }

    }

}
