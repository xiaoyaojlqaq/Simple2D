using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyHurtTrigger : MonoBehaviour
{
    public enemy enemy;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("attackEnemyColl"))
        {
            Atk atk= collision.GetComponent<Atk>();
            atk.GetInfor();
            enemy.Hurt(atk.atk,atk.toward,atk.force);
        }
    }
}
