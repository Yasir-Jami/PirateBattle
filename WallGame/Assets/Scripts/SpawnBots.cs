using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnBots : MonoBehaviour
{
    public GameObject GamePlay;
    // Spawning timers
    public float spawnTime, countdown;

    // List of SpawnPoints and last Spawn Point
    private GameObject[] spawnList;
    private Vector3 lastSpawn;

    // NPC object
    public BoatFSM BotShip;

    //List of Current bots and number of bots in scene, nad max number of bots in scene
    public GameObject[] botList;
    private int botCount;
    public int maxCount = 5;

    void Start()
    {
        countdown = spawnTime;
        Initialize();
    }

    // Gets the spawnPoints, and bots
    void Initialize() 
    {
        // Get the list of spawn points, bots, and number of bots
        spawnList = GameObject.FindGameObjectsWithTag("SpawnPoint");
        UpdateBots();
    }

    // Update is called once per frame
    void Update()
    {
        if (GamePlay.activeSelf) {
            countdown -= Time.deltaTime;
            
            if (countdown <= 0)
            {
                UpdateBots();
                if (botCount < maxCount)
                {
                    //int diff = maxCount - botCount;
                    //SpawnFill(diff);
                    Spawn();
                }

                //Resets the countDown
                countdown = spawnTime;
            }
        }
    }

    // Spawns multiple ships at random spawn points
    void SpawnFill(int diff) 
    {
        for (int i = 0; i < diff;i++)
        {
            Spawn();
        }
    }

    void Spawn()
    {
        // Gets the random spawn point and spawns the bot at that point
        int index = Random.Range(0, 5);
        Vector3 checkPoint = spawnList[index].transform.position;

        //Error Check
        if (lastSpawn == null) {
            lastSpawn = checkPoint;
        }
        //Ensures the Boats do not spawn at the same spot
        else if (lastSpawn == checkPoint)
        {
            if ((index + 1) > 5) {
                --index;
            }
            else {
                ++index;
            }
            lastSpawn = checkPoint;
        }
        int yRotation = GetRotation(spawnList[index].transform.position);
        BoatFSM Bot = Instantiate(BotShip, spawnList[index].transform.position, Quaternion.Euler(0, yRotation, 0)); 
        Bot.SetEntry();
    }

    // Gets the BotList and Number of Bots in the scene
    void UpdateBots()
    {
        botList = GameObject.FindGameObjectsWithTag("Bot");
        botCount = botList.Length;
    }

    private int GetRotation(Vector3 targetPos)
    {
        int rotation = 0;

        if (targetPos.x == 525) 
        {
            rotation = 0;
        }
        else if (targetPos.x == -350) 
        {
            rotation = 0;
        }
        else if (targetPos.x == 225 || targetPos.x == 800) 
        {
            rotation = 180;
        }
        else if (targetPos.x == 1200) 
        {
            rotation = -90;
        }

        return rotation;
    }
}
