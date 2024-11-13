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

    void Start()
    {
        PlayerTitle.text = "Player" + PlayerData.GetPlayerNum();
        PlayerShipTitle.text = PlayerData.GetShipName();
        PlayerShipColor.GetComponent<Image>().color = PlayerData.GetShipColor();
    }

    public void ChangeColor(Color newColor) {
        PlayerShipColor.GetComponent<Image>().color = newColor;
    }

    public void ChangeShipName(string newShipName)
    {
        PlayerShipTitle.text = newShipName;
    }

}
