using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameStartScript : MonoBehaviour
{
    public GameObject GameStart;
    [SerializeField] Image circle;
    [SerializeField] TextMeshProUGUI TimerText;
    public int duration;
    public int remaining;

    private void Start() {
        Current(duration);
    }

    private void Current(int seconds) {
        remaining = seconds;
        StartCoroutine(UpdateTimer());
    }

    // Enumerates to update the visual timer bar
    private IEnumerator UpdateTimer()
    {
        while (remaining >= 0) {
            circle.fillAmount = Mathf.InverseLerp(0, duration, remaining);
            TimerText.text = remaining.ToString();
            --remaining;
            yield return new WaitForSeconds(1f);
        }
        GameStart.SetActive(false);
    }

}
