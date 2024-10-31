using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnBots : MonoBehaviour
{
    // Spawning timers
    public float spawnTime, countdown;

    // List of SpawnPoints and last Spawn Point
    private GameObject[] spawnList;
    private Vector3 lastSpawn;

    // NPC object
    public GameObject bot;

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
        countdown -= Time.deltaTime;
        
        if (countdown <= 0)
        {
            UpdateBots();
            if (botCount < maxCount)
            {
                int diff = maxCount - botCount;
                for (int i = 0; i < diff;i++)
                {
                    Spawn();
                }
            }

            //Resets the countDown
            countdown = spawnTime;
        }
    }

    // Spawns the Object at a random spawn point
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
        Instantiate(bot, spawnList[index].transform.position, Quaternion.identity);
    }

    // Gets the BotList and Number of Bots in the scene
    void UpdateBots()
    {
        botList = GameObject.FindGameObjectsWithTag("Bot");
        botCount = botList.Length;
    }
}
