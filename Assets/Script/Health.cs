using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int CurrentHealth;
    //public AudioSource bonk;

    public void TakeDamage()
    {
        
        CurrentHealth--;
        if (CurrentHealth <= 0)
        {
            Destroy(gameObject);
            //bonk.Play();
        }
    }
}
