using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayersData : MonoBehaviour
{
    private string[] ShipNames = {"The Creaking Galleon", "The Raging Shark", "The Tardy Guppy", "The Groggy Barge"};
    private Color[] ShipColours = {new Color(255,0,0), new Color(0,255,0), new Color(0,0,255), new Color(255,255,0)};
    private PlayerData[] PlayersInfo;
    // Start is called before the first frame update
    void Start()
    {
        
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
}
