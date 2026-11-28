using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class poisonScript : MonoBehaviour
{
    public int atk;
    readonly HashSet<enemy> affectedEnemies = new HashSet<enemy>();

    private void Start()
    {
        StartCoroutine(hurt2());
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            enemy target = collision.GetComponentInParent<enemy>();
            if (target != null)
            {
                affectedEnemies.Remove(target);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            enemy target = collision.GetComponentInParent<enemy>();
            if (target != null && affectedEnemies.Add(target))
            {
                StartCoroutine(hurt1(target));
            }
        }
    }

    IEnumerator hurt1(enemy target)
    {
        while (target != null && affectedEnemies.Contains(target))
        {
            yield return new WaitForSeconds(1f);
            if (target == null || !affectedEnemies.Contains(target))
            {
                yield break;
            }

            target.Hurt(atk, Vector2.zero, 0);
        }
    }

    IEnumerator hurt2()
    {
        yield return new WaitForSeconds(15f);
        Destroy(gameObject);
    }
}
