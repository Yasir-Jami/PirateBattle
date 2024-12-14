using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerData : MonoBehaviour
{
    [SerializeField] private PlayersData PlayersData;
    [SerializeField] private GameObject AddButton;
    [SerializeField] private PlayerInfoScreen PlayerInfoScreen;
    [SerializeField] private GameObject PlayerPanel;

    private bool Status = false;
    private bool isReady = false;

    [SerializeField] private int PlayerNum;

    private string ShipName;

    private Color ShipColor;

    public bool getStatus()
    {
        return Status;
    }

    public bool getReady()
    {
        return isReady;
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

    //Sets status
    public void SetStatus(bool status) 
    {
        Status = status;
    }

    //Sets isReady
    public void SetReady(bool ready)
    {
        isReady = ready;
        PlayersData.resetTimer();
    }

    public void RemovePlayer()
    {
        DeactivatePlayer();
        PlayerPanel.SetActive(false);
        AddButton.SetActive(true);
        PlayersData.resetTimer();
    }

    public void AddPlayer() 
    {
        AddButton.SetActive(false);
        PlayerPanel.SetActive(true);
        //Debug.Log(PlayerNum);
        PlayersData.GiveValues(PlayerNum);
        PlayersData.resetTimer();
    }

    public void NextShipName()
    {
        ShipName = PlayersData.SwapName(ShipName, 1);
        PlayerInfoScreen.UpdateName();
        PlayersData.resetTimer();
    }

    public void PrevShipName() 
    {
        ShipName = PlayersData.SwapName(ShipName, 0);
        PlayerInfoScreen.UpdateName();
        PlayersData.resetTimer();
    }

    public void ChangeColor()
    {
        ShipColor = PlayersData.SwapColor(ShipColor);
        PlayerInfoScreen.UpdateColor();
        PlayersData.resetTimer();
    }

    public void InitializePlayer(bool status, string ShipName, Color ShipColor)
    {
        SetStatus(status);
        SetShipName(ShipName);
        SetPlayerColor(ShipColor);
        PlayerInfoScreen.UpdateData();
        //Debug.Log("ShipName: " + ShipName + " ShipColor: " + ShipColor + " Status: " + status);
    }

    public void DeactivatePlayer()
    {
        PlayersData.GetReturnedValues(ShipName, ShipColor);
        SetStatus(false);
        SetReady(false);
        SetShipName("");
        SetPlayerColor(new Color(255,255,255));
        PlayerInfoScreen.UpdateData();
    }

}
