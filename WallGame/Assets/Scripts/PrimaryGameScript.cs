using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PrimaryGameScript : MonoBehaviour
{
    public GameObject PrimaryGame; 
    [SerializeField] Image circle;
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
            --remaining;
            yield return new WaitForSeconds(1f);
        }
        Debug.Log(PrimaryGame.activeSelf);
        PrimaryGame.SetActive(false);
        Debug.Log(PrimaryGame.activeSelf);
    }


}
