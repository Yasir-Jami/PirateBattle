using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayersData : MonoBehaviour
{
    private string[] ShipNames = {"The Creaking Galleon", "The Raging Shark", "The Tardy Guppy", "The Groggy Barge"};
    private Color[] ShipColours = {new Color(255,0,0), new Color(0,255,0), new Color(0,0,255), new Color(255,255,0)};
    private PlayerData[] PlayersInfo;

    [SerializeField] public PlayerData Player1;
    [SerializeField] public PlayerData Player2;
    [SerializeField] public PlayerData Player3;

    // Start is called before the first frame update
    void Start()
    {
        InitializePlayer(Player1, true, ShipNames[0], ShipColours[0]);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public PlayerData[] GetPlayersInfo()
    {
        return PlayersInfo;
    }


    public Color[] getShipColours() {
        return ShipColours;
    }

    public void LoadGame()
    {
        PlayerDataController.players = PlayersInfo;
        SceneManager.LoadScene("MainScene");
    }

    public void InitializePlayer(PlayerData Player, bool isActive, string ShipName, Color ShipColor)
    {
        Player.SetActive(isActive);
        Player.SetShipName(ShipName);
        Player.SetPlayerColor(ShipColor);
    }
}
