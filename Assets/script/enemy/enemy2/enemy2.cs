using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class enemy2 : enemy
{

    public SpriteRenderer[] renderers;
    public override void Attack()
    {
        animator.Play("attack");
        //onAttack = true;
    }

    public override void Hurt(int atk, Vector2 toward, float force)
    {
        if (!isDeath && !isHurt)
        {
            isHurt = true;
            currHp -= atk;
            rigidbody.AddForce(toward * force/2, ForceMode2D.Impulse);
            //cameraShake.instance.Shake(GetComponent<CinemachineImpulseSource>(), toward, 1.5f);
            Invoke("ResetIsHurt", 0.5f);
            if (currHp <= 0)
            {
                Time.timeScale = 0.1f;
                Invoke("ReturnTimeScale", 0.04f);
                isDeath = true;
                TranslateState(StateTpye.Dead);
                return;
            }
            Particle.Play();
        }
    }
    void ReturnTimeScale()
    {
        Time.timeScale = 1;
    }
    public void appear()
    {
        renderers[0].sprite = null;
        renderers[1].sprite = null;
    }

    public void BoomAnimation()
    {
        deadParticle.Play();
        cameraShake.instance.Shake(GetComponent<CinemachineImpulseSource>(), toward, 3f);
    }
}
