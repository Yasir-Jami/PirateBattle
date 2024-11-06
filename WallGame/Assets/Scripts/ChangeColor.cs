using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeColor : MonoBehaviour
{
    public Image image;

    public PlayersData PlayersData;

    public void Start() {

    }

    public void change() {
        image.GetComponent<Image>().color = new Color(255,255,0);
    }
}
