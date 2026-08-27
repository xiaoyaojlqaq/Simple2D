using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class deadState : IState
{
    enemy enemy;
    public deadState(enemy enemy1)
    {
        enemy = enemy1;
    }

    public void OnEnter()
    {
        enemy.animator.Play("dead");
    }
    public void OnUpdate()
    {

        if (enemy.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.2)
        {
            enemy.rigidbody.drag = 10;
        }
    }
    public void OnExit()
    {

    }
}
