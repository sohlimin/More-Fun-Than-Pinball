using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoseArea : MonoBehaviour
{
    private void OnTriggerEnter(Collider collider)
    {
        Debug.Log("bla");
        ball ball = collider.transform.GetComponent<ball>();

        if (ball)
        {
            Destroy(ball);
        }
    }

}
