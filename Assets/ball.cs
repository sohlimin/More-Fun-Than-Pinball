using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class ball : MonoBehaviour
{
    public GameObject access;
    public OpenDoor opendoor;
    public GameObject theKEY;
    public GameObject win;


    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Hit" + collision.gameObject.name);
        Health health = collision.transform.GetComponent<Health>();
        if (health)
        {
            health.TakeDamage();
            Sc.count++;
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("triggeredddd");
        if (other.transform.tag == "key")
        {
            opendoor.KaiMen();
            access.GetComponent<Collider>().isTrigger = true;
            Destroy(theKEY);
        }
        else if (other.transform.tag == "win")
        {
            win.SetActive(true);

        }
        else if (other.transform.tag == "lose")
        {
            Scene scene = SceneManager.GetActiveScene(); 
            SceneManager.LoadScene(scene.name);
        }
    }


}
