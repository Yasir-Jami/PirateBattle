using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    //Load GameObjects for game
    public GameObject GameStartScreen;
    public GameObject GamePlayScreen;
    public GameObject GameOverScreen;

    // Start is called before the first frame update
    void Start()
    {
        GameStartScreen.SetActive(true);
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
        if (GameStartScreen.activeSelf == false)
        {
            GamePlayScreen.SetActive(true);
        }
        if ((GameStartScreen.activeSelf == false) && (GamePlayScreen.activeSelf == false))
        {
            GameOverScreen.SetActive(true);
        }
    }
}
