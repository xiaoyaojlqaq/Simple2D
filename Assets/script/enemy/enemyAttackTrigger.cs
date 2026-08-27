using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyAttackTrigger : MonoBehaviour
{
    public float timer;
    

    public enemy enemy;
    private void Start()
    {
        timer = 1;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("player")&&!enemy.isDeath)
        {
            //enemy.TranslateState(StateTpye.Idle);
            enemy.isAttack=false;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("player") && !enemy.isDeath && !enemy.isAttack)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                enemy.isAttack = true;
                timer = enemy.attackTime;
            }
        }
    }

}
