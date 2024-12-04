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
        Debug.Log("PlayerList Count: " + count);
        int lastIndex = 0;
        for (int i = 0;i < count;i++)
        {
            PlayerData newPlayerData = PlayerList[i];
            yRotation = GetRotation(SpawnList[lastIndex].transform.position);
            Player newPlayer = Instantiate(PlayerShip, SpawnList[lastIndex].transform.position, Quaternion.Euler(0, yRotation, 0));
            newPlayer.SetShipColour(newPlayerData.GetShipColor());
            lastIndex++;      
        }

        //Checks remaining space, then spawns bots in remaining spawn points
        if (count < 3) {
            int botCount = 3 - count;
            for (int b = 0;b < botCount;b++)
            {
                yRotation = GetRotation(SpawnList[lastIndex].transform.position);
                BoatFSM Bot = Instantiate(BotShip, SpawnList[lastIndex].transform.position, Quaternion.Euler(0, yRotation, 0));
                Bot.Activate();
                lastIndex++;
            }
        }
    }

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
}
