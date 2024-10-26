using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scoreboard : MonoBehaviour
{
    public Player player1;
    public Player player2;
    public Player player3;

    // Start is called before the first frame update
    void Start()
    {
        // Draw text
    }

    // Update is called once per frame
    void Update()
    {
        displayScore();
    }

    // Display current score of all players
    void displayScore()
    {
        /*
        player1text = player1.score;
        player2text = player2.score;
        player3text = player3.score;
        */
    }
}
