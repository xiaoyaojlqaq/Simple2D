using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyAtk : Atk
{
    public enemy enemy;
    public override void GetInfor()
    {
        atk = enemy.atk;
        force = enemy.atkForce;
        toward = enemy.toward;
    }
}
