using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class randomGenerationEnemy : MonoBehaviour
{
    public int destoryTime;
    public bool isDestory;
    public GameObject[] enemys;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("player"))
        {
            return;
        }

        if (isDestory)
        {
            Destroy(Instantiate(enemys[Random.Range(0, enemys.Length)], transform.position, Quaternion.identity), destoryTime);
        }
        else
        {
            Instantiate(enemys[Random.Range(0, enemys.Length)], transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
