using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy5 : enemy
{
    public GameObject enemyThorn;
    public override void Attack()
    {
        animator.Play("attack");
        Vector2 pos=new Vector2(player.playerTrans.position.x, player.playerTrans.position.y+2.5f);
        Destroy(Instantiate(enemyThorn, pos, Quaternion.identity), 1f);
    }
}
