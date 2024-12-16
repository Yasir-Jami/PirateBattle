using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverScript : MonoBehaviour
{
    [SerializeField] private Scoreboard scoreboard;
    
    //Variables for timer
    [SerializeField] Image circle;
    public int duration;
    public int remaining;

    public void StartScript() {
        remaining = duration;
        Current(duration);
    }

    private void Current(int seconds) {
        //remaining = seconds;
        StartCoroutine(UpdateTimer());
    }

    // Enumerates to update the visual timer bar
    private IEnumerator UpdateTimer()
    {
        while (remaining >= 0) {
            circle.fillAmount = Mathf.InverseLerp(0, duration, remaining);
            --remaining;
            yield return new WaitForSeconds(1f);
        }
        BackToMenu();
    }

    public void BackToMenu()
    {
        PlayerDataController.players = new List<PlayerData>();
        SceneManager.LoadScene("MainMenu");
    }
}
