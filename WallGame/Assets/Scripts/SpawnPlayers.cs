using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlayers : MonoBehaviour
{
    //Get List of Players
    public GameObject[] PlayerList;
    //public GameObject[] PlayerList = PlayerDataController.players

    public GameObject[] SpawnList;

    // Player And Bot Objects
    public GameObject Player;
    public GameObject Bot;
    
    // Start is called before the first frame update
    void Start()
    {
        SpawnList = GameObject.FindGameObjectsWithTag("PlayerSpawnPoint");
        Spawn();
    }

    //Spawns the players from the list and fills the remaining spots with bots
    private void Spawn() {
        int count = PlayerList.Length;
        for (int i = 0;i < count;i++)
        {
            Instantiate(Player, SpawnList[i].transform.position, Quaternion.identity);
        }

        //Checks remaining space, then spawns bots in remaining spawn points
        if (count < 3) {
            int botCount = 3 - count;
            for (int b = 0;b < botCount;b++)
            {
                Instantiate(Bot, SpawnList[b+1].transform.position, Quaternion.identity);
            }
        }
    }
}
