using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fragment : MonoBehaviour
{
    float timer;


    private void Update()
    {
        timer += Time.deltaTime;
        if(timer >= 5f)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            collision.GetComponentInParent<enemy>().currSpeed -= 1;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            collision.GetComponentInParent<enemy>().currSpeed = collision.GetComponentInParent<enemy>().speed;
        }
    }
}
