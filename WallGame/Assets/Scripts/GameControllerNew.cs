using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControllerNew : MonoBehaviour
{
    //Load Players Information
    private List<PlayerData> PlayersList = new List<PlayerData>();

    //Load GameObjects for game
    public GameObject GameStartScreen;
    public GameObject GamePlayScreen;
    public GameObject GameOverScreen;

    //Load HUD Scripts
    public GameStartScript GameStartScript;
    public PrimaryGameScript PrimaryGameScript;
    public GameOverScript GameOverScript;

    //Declares NPC and List of NPCs in game
    public GameObject[] NPCs;
    public GameObject NPC;
    public BoatFSM BoatFSM;


    // Start is called before the first frame update
    void Start()
    {
        PlayersList = PlayerDataController.players;
        NPCs = GameObject.FindGameObjectsWithTag("Bot");
        //Debug.Log(NPCs[0].GetComponent<BoatFSM>());
        PauseBots();
        GameStartScreen.SetActive(true);
        GameStartScript.StartScript();
        GamePlayScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        //Time.timeScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(GameStartScreen.activeSelf);
        //Debug.Log(GamePlayScreen.activeSelf);
        //Debug.Log(GameOverScreen.activeSelf);
        if (GameStartScreen.activeSelf == true && GameStartScript.remaining == -2)
        {
            GameStartScreen.SetActive(false);
            GamePlayScreen.SetActive(true);
            PrimaryGameScript.StartScript();
            PlayBots();
        }
        if (GamePlayScreen.activeSelf == true && PrimaryGameScript.remaining == -2)
        {
            PauseBots();
            GamePlayScreen.SetActive(false);
            GameOverScreen.SetActive(true);
            GameOverScript.StartScript();
        }
    }

    private void PauseBots() {
        NPCs = GameObject.FindGameObjectsWithTag("Bot");
        for (int b = 0;b < NPCs.Length;b++)
        {
            NPCs[b].GetComponent<BoatFSM>().SetNone();
        }
    }

    private void PlayBots() {
        for (int b = 0;b < NPCs.Length;b++)
        {
            NPCs[b].GetComponent<BoatFSM>().SetPatrol();
        }
    }
}
