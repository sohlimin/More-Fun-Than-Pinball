using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenDoor : MonoBehaviour
{

    public static Animation opensesame;
    

    public void Start()
    {
        opensesame = gameObject.GetComponent<Animation>();

    }

    public void KaiMen()
    {
        opensesame.Play();
        
    }
}
