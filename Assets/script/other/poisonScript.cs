using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class poisonScript : MonoBehaviour
{
    public int atk;
    bool isExit;
    private void Start()
    {
        StartCoroutine(hurt2());
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            isExit = true;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            isExit = false;
            StartCoroutine(hurt1(collision.GetComponentInParent<enemy>()));

        }
    }

    IEnumerator hurt1(enemy enemy)
    {
        while (!isExit)
        {
            yield return new WaitForSeconds(1f);
            enemy.Hurt(atk, Vector2.zero, 0);
        }
    }

    IEnumerator hurt2()
    {
        yield return new WaitForSeconds(15f);
        Destroy(gameObject);
    }
}
