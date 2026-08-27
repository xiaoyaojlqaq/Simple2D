using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class poisonPotionDropObjectScript : MonoBehaviour
{
    public GameObject poisonObject;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Instantiate(poisonObject, transform.position, Quaternion.identity);
        AudioManager.instance.playPoisonAudio();
        Destroy(gameObject);
    }
}
