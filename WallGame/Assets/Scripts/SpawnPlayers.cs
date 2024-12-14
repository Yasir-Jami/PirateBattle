using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlayers : MonoBehaviour
{
    //Get List of Players
    private List<PlayerData> PlayerList = new List<PlayerData>();

    public GameObject[] SpawnList;
    public List<int> indexes = new List<int>();

    // Player And Bot Objects
    public Player PlayerShip;
    public BoatFSM BotShip;
    
    // Start is called before the first frame update
    void Start()
    {
        PlayerList = PlayerDataController.players;
        Spawn();
    }

    //Spawns the players from the list and fills the remaining spots with bots
    private void Spawn() {
        int count = 0;
        int yRotation = 0;
        if (PlayerList != null)
        {
            count = PlayerList.Count;
        }
        //Debug.Log("PlayerList Count: " + count);
        for (int i = 0;i < count;i++)
        {
            PlayerData newPlayerData = PlayerList[i];
            int targetIndex = getPlayerSpawnPoint(newPlayerData.GetPlayerNum());
            yRotation = GetRotation(SpawnList[targetIndex].transform.position);
            Player newPlayer = Instantiate(PlayerShip, SpawnList[targetIndex].transform.position, Quaternion.Euler(0, yRotation, 0));
            newPlayer.SetShipColour(newPlayerData.GetShipColor()); 
            newPlayer.gameObject.name = newPlayerData.GetShipName();    
        }

        //Checks remaining space, then spawns bots in remaining spawn points
        if (count < 3) {
            int botCount = 3 - count;
            for (int b = 0;b < botCount;b++)
            {
                int targetIndex = getBotSpawnPoint();
                yRotation = GetRotation(SpawnList[targetIndex].transform.position);
                BoatFSM Bot = Instantiate(BotShip, SpawnList[targetIndex].transform.position, Quaternion.Euler(0, yRotation, 0));
                Bot.Activate();
            }
        }
    }

    //Gets the necessary rotation based on spawn point
    private int GetRotation(Vector3 targetPos)
    {
        int rotation = 0;

        if (targetPos.x == 200) 
        {
            rotation = 90;
        }
        else if (targetPos.x == 500) 
        {
            rotation = 0;
        }
        else if (targetPos.x == 825) 
        {
            rotation = -90;
        }

        return rotation;
    }

    //Gets the Player spawnpoint by their player num
    private int getPlayerSpawnPoint(int playerNum)
    {
        int index = 0;
        if (playerNum == 1)
        {
            index = 0;
        }
        else if (playerNum == 2)
        {
            index = 1;
        }
        else if (playerNum == 3)
        {
            index = 2;
        }
        indexes.Add(index);
        return index;
    }

    //Checks if indexed spawnpoint has been used
    private bool checkSpawnPoint(int index)
    {
        for (int i = 0; i < indexes.Count;i++)
        {
            if (index == indexes[i])
            {
                return true;
            }
        }
        return false;
    }

    //Gets the bot spawn spoint
    private int getBotSpawnPoint() 
    {
        int index = 0;
        for (int b = 0;b < SpawnList.Length;b++)
        {
            bool canSpawn = checkSpawnPoint(b);
            if (canSpawn == false)
            {
                index = b;
                break;
            }
        }
        indexes.Add(index);
        return index;
    }
}
