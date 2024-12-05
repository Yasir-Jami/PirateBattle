using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuSpawn : MonoBehaviour
{
    // Spawning timers
    public float spawnTime, countdown;

    // List of SpawnPoints and last Spawn Point
    private GameObject[] spawnList;
    private Vector3 lastSpawn;
    private List<int> spawnIndexes = new List<int>();
    private List<int> colorIndexes = new List<int>();

    // NPC object
    public BoatFSM BotShip;

    //List of Current bots and number of bots in scene, nad max number of bots in scene
    public GameObject[] botList;
    private int botCount;
    public int maxCount = 5;

    private Dictionary<string, Material> colourMaterials;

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
                Spawn();
            }

            //Resets the countDown
            countdown = spawnTime;
        }
        
    }

    //Spawns individual ships
    void Spawn()
    {
        // Gets the random spawn point and spawns the bot at that point
        int index = Random.Range(0, 4);
        bool used = checkList(index, spawnIndexes);
        if (used == true)
        {
            while (used == true)
            {
                index = Random.Range(0, 4);
                used = checkList(index, spawnIndexes);
            }
        }
        Vector3 checkPoint = spawnList[index].transform.position;

        //Error Check
        if (lastSpawn == null) {
            lastSpawn = checkPoint;
        }

        //Adds to index list, shrinks if full
        spawnIndexes.Add(index);
        shrinkList(spawnIndexes, 4);

        int yRotation = GetRotation(spawnList[index].transform.position);
        BoatFSM Bot = Instantiate(BotShip, spawnList[index].transform.position, Quaternion.Euler(0, yRotation, 0));
        Bot.SetPatrol();
        setRandomColor(Bot);
    }

    // Gets the BotList and Number of Bots in the scene
    void UpdateBots()
    {
        botList = GameObject.FindGameObjectsWithTag("Bot");
        botCount = botList.Length;
    }

    //Rotates the ship based on spawn point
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

    //Sets a random color for a new ship, ensures it's unique
    public void setRandomColor(BoatFSM boat) {
        int index = Random.Range(0, 7);

        bool used = checkList(index, colorIndexes);

        if (used == true)
        {
            while (used == true)
            {
                index = Random.Range(0, 7);
                used = checkList(index, colorIndexes);
            }
        }

        if (index == 0)
        {
            boat.GetComponent<ColourChange>().SetColour("Red");
        }

        if (index == 1)
        {
            boat.GetComponent<ColourChange>().SetColour("Green");
        }

        if (index == 2)
        {
            boat.GetComponent<ColourChange>().SetColour("Blue");
        }

        if (index == 3)
        {
            boat.GetComponent<ColourChange>().SetColour("Yellow");
        }

        if (index == 4)
        {
            boat.GetComponent<ColourChange>().SetColour("Orange");
        }

        if (index == 5)
        {
            boat.GetComponent<ColourChange>().SetColour("Purple");
        }

        if (index == 6)
        {
            boat.GetComponent<ColourChange>().SetColour("Magenta");
        }

        //Adds to index list, shrinks if full
        colorIndexes.Add(index);
        shrinkList(colorIndexes, 7);
    }

    //Checks if index of target list was already used
    private bool checkList(int index, List<int> intList)
    {
        for (int p = 0;p < intList.Count;p++)
        {
            if (index == intList[p])
            {
                return true;
            }
        }
        return false;
    }

    //Shrinks the list if at max size
    private void shrinkList(List<int> intList, int maxSize)
    {
        if (intList.Count == maxSize)
        {
            intList.RemoveAt(0);
        }
    }

}
