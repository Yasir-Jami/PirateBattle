using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlayers : MonoBehaviour
{
    //Get List of Players
    private List<PlayerData> PlayerList = new List<PlayerData>();
    //public GameObject[] PlayerList = PlayerDataController.players

    public GameObject[] SpawnList;

    // Player And Bot Objects
    public Player PlayerShip;
    public BoatFSM BotShip;
    
    // Start is called before the first frame update
    void Start()
    {
        SpawnList = GameObject.FindGameObjectsWithTag("PlayerSpawnPoint");
        PlayerList = PlayerDataController.players;
        Spawn();
    }

    //Spawns the players from the list and fills the remaining spots with bots
    private void Spawn() {
        int count = PlayerList.Count;
        Debug.Log("PlayerList Count: " + count);
        for (int i = 0;i < count;i++)
        {
            PlayerData newPlayerData = PlayerList[i];
            Player newPlayer = Instantiate(PlayerShip, SpawnList[i].transform.position, Quaternion.identity);
            newPlayer.SetShipColour(newPlayerData.GetShipColor());        
        }

        //Checks remaining space, then spawns bots in remaining spawn points
        if (count < 3) {
            int botCount = 3 - count;
            for (int b = 0;b < botCount;b++)
            {
                BoatFSM Bot = Instantiate(BotShip, SpawnList[b+1].transform.position, Quaternion.identity);
                Bot.SetNone();
            }
        }
    }
}
