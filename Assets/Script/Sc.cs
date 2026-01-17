using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Sc : MonoBehaviour
{
    [SerializeField] public TMP_Text scoreText;
    public static int count;


    public void Update()
    {
        scoreText.text = "Score: " + count.ToString();

    }

}
