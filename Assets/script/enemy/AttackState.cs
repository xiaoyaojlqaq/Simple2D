using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class AttackState : IState
{
    enemy enemy;
    public AttackState(enemy enemy1)
    {
        enemy = enemy1;
    }
    public void OnEnter()
    {
        enemy.Attack();
        enemy.isAttack = true;
    }
    public void OnUpdate()
    {
        if (enemy.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            enemy.TranslateState(StateTpye.Idle);
        }
    }
    public void OnExit()
    {
        enemy.isAttack = false;
    }
}
