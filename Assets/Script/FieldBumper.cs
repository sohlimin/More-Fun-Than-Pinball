using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FieldBumper : MonoBehaviour
{   public float bounceForce = 1f;

    private void OnCollisionEnter(Collision collision)
    {
        Ball ball = collision.transform.GetComponent <Ball>();
        if (ball)
        {    ball.GetComponent<Rigidbody>().AddForce(-(collision.contacts[0].normal * bounceForce), ForceMode.VelocityChange);
        }
    }
}
