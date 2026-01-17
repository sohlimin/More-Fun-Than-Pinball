using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipperScript : MonoBehaviour
{
    public float restPosition = 0f;
    public float pressedPosition = 45f;
    public float hitStrength = 100000f;
    public float flipperDamper = 50f;
    HingeJoint hinge;
    public string inputName;
    public GameObject tutoriala;
    public GameObject tutorialb;
    void Start()
    {
        hinge = GetComponent<HingeJoint>();
        hinge.useSpring = true;
    }


    void Update()
    {
        JointSpring spring = new JointSpring();
        spring.spring = hitStrength;
        spring.damper = flipperDamper;

        if (Input.GetAxis(inputName) == 1)
        {
            spring.targetPosition = pressedPosition;
        }
        else
        {
            spring.targetPosition = restPosition;
        }
        hinge.spring = spring;
        hinge.useLimits = true;
        hinge.enableCollision = true;


        if (Input.GetKeyDown(KeyCode.A))
        {
            tutoriala.SetActive(false);
            tutorialb.SetActive(false);
        }
    }




}
