using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bounce : MonoBehaviour
{
    public float bounceForce = 1.3f;
    void OnCollisionEnter(Collision collision)
    {
        Ball ball = collision.transform.GetComponent<Ball>();

        if (ball)
        {
            ball.rigidBody.AddForce(-(collision.contacts[0].normal * bounceForce), ForceMode.VelocityChange);
        }
    }
}
