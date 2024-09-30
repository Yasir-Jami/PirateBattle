using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TimeScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] float remaining;

    // Update is called once per frame
    void Update()
    {
        if (remaining <= 0) {
            remaining = 0;
            BackToMenu();
        }
        else if (remaining > 0) {
            remaining -= Time.deltaTime;
        }

        int minutes = Mathf.FloorToInt(remaining / 60);
        int seconds = Mathf.FloorToInt(remaining % 60);
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
