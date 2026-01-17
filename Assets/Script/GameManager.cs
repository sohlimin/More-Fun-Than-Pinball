using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    Health[] healths;
    bool spawnedKey = false;
    public GameObject key;
    // Start is called before the first frame update
    void Start()
    {
        
        healths = GameObject.FindObjectsOfType<Health>();
    }

    private void Update()
    {
        int numAlive = 0;
        foreach (Health health in healths)
        {
            if (health != null)
            {
                numAlive++;
            }
        }
        Debug.Log(numAlive + " healths out of " + healths.Length + " are alive!");
        if (numAlive == 0 && !spawnedKey)
        {
            key.SetActive(true);
            spawnedKey = true;
        }
        
    }
}
