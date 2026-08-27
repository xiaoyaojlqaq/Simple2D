using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : IState
{
    enemy enemy;
    public IdleState(enemy enemy1)
    {
        enemy = enemy1;
    }
    public void OnEnter()
    {
        enemy.animator.Play("idle");

    }
    public void OnUpdate()
    {
        if (!enemy.isDeath)
        {
            Patrol();
            if (!enemy.isAttack && !enemy.isHurt)
            {
                Move();
            }

            Chase();
            if (enemy.isAttack)
            {
                enemy.TranslateState(StateTpye.Attack);
            }
        }
    }
    public void OnExit()
    {

    }


    //追击
    void Chase()
    {
        if (enemy.isChase)
        {
            if ((enemy.transform.position.x - player.playerTrans.position.x) > 1)
            {
                enemy.walktoward = Vector2.left;
            }
            else if ((player.playerTrans.position.x - enemy.transform.position.x) > 1)
            {
                enemy.walktoward = Vector2.right;
            }
            else
            {
                enemy.walktoward = Vector2.zero;
            }
        }
    }

    //巡逻
    void Patrol()
    {
        if (!enemy.isChase)
        {
            if (enemy.transform.position.x < enemy.patrolPoints[0].position.x)
            {
                enemy.walktoward = Vector2.right;


            }
            else if (enemy.transform.position.x > enemy.patrolPoints[1].position.x)
            {
                enemy.walktoward = Vector2.left;
            }
        }
    }

    void Move()
    {
        if (enemy.walktoward == Vector2.left)
        {
            enemy.toward = Vector2.left;
            enemy.rigidbody.velocity = new Vector2(-enemy.currSpeed, enemy.rigidbody.velocity.y);
            enemy.transform.localScale = new Vector2(1, 1);
        }
        else if (enemy.walktoward == Vector2.right)
        {
            enemy.toward = Vector2.right;
            enemy.rigidbody.velocity = new Vector2(enemy.currSpeed, enemy.rigidbody.velocity.y);
            enemy.transform.localScale = new Vector2(-1, 1);
        }
        else
        {
            enemy.rigidbody.velocity = new Vector2();
        }

    }
}
