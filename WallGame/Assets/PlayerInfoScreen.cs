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

    public void UpdateData()
    {
        PlayerTitle.text = "Player " + PlayerData.GetPlayerNum();
        PlayerShipTitle.text = PlayerData.GetShipName();
        PlayerShipColor.GetComponent<Image>().color = PlayerData.GetShipColor();
        Debug.Log(PlayerData.GetShipName());
        Debug.Log(PlayerData.GetShipColor());
    }

    public void UpdateName()
    {
        PlayerShipTitle.text = PlayerData.GetShipName();
    }

    public void UpdateColor()
    {
         PlayerShipColor.GetComponent<Image>().color = PlayerData.GetShipColor();
    }

}
