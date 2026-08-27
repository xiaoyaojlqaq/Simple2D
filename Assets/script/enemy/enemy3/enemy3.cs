using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy3 : enemy
{
    public GameObject enemypixSquare;
    public Transform pixGameObject;
    public ParticleSystem attackParticle;
    public override void Attack()
    {
        if (!Physics2D.Raycast(pixGameObject.position, (player.playerTrans.position - pixGameObject.position), 10, LayerMask.GetMask("collTilemap")))
        {
            animator.Play("attack");
            //onAttack = true;
        }
    }
    public void attackAnima()
    {
        GameObject gameObject1=Instantiate(enemypixSquare, pixGameObject.position, Quaternion.identity);
        gameObject1.GetComponent<Rigidbody2D>().velocity = (player.playerTrans.position - pixGameObject.position).normalized * 10;
    }

    public void attackParticlePlay()
    {
        attackParticle.Play();
    }
}
