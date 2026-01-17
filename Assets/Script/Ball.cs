using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{   public Rigidbody rigidBody { get; private set; }

    void Awake()
    {   rigidBody = GetComponent<Rigidbody>();
    }

    public void AddForce(Vector3 force)
    {
        rigidBody.AddForce(force, ForceMode.VelocityChange);
    }
}
