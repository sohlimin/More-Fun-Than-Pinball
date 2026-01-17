using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallReturn : MonoBehaviour

{
    public GameObject target;
    Vector3 startPos;
void Start()
{
    startPos = transform.position;
}

void Update()
{
    if (transform.position.z > target.transform.position.z)
    {
        transform.position = startPos;
    }
}
}

