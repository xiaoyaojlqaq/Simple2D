using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class boss : enemy
{
    public GameObject generationPotion;
    public GameObject enemypixSquare;
    public Transform attack3Potion;
    public Image HpImage;
    public GameObject sceneAninationCanvas;
    public override void Hurt(int atk, Vector2 toward, float force)
    {
        if (!isDeath && !isHurt)
        {
            isHurt = true;
            currHp -= atk;
            HpImage.fillAmount = (float)currHp / (float)HP;
            cameraShake.instance.Shake(GetComponent<CinemachineImpulseSource>(), toward, 1.5f);
            Invoke("ResetIsHurt", 0.5f);
            if (currHp <= 0)
            {
                Time.timeScale = 0.1f;
                isDeath = true;
                deadParticle.Play();
                Invoke("ReturnTimeScale", 0.04f);
                return;
            }
            Particle.Play();
        }
    }
    void ReturnTimeScale()
    {
        Time.timeScale = 1;
    }
    public override void Attack()
    {
        int random = Random.Range(1, 100);
        if (random < 50)//50%
        {
            animator.Play("attack1");
        }
        else if (random >= 50 && random < 80)//30%
        {
            animator.Play("attack2");
        }
        else//20%
        {
            animator.Play("attack3");
        }
    }

    public void GenerationEnemy()
    {
        Vector2 pos=new Vector2(Random.Range(patrolPoints[0].position.x, patrolPoints[1].position.x), patrolPoints[0].position.y);
        Instantiate(generationPotion, pos, Quaternion.identity);
    }

    public void UseAttack3()
    {
        for (int i = 0; i < 4; i++)
        {
            //GameObject gameObject1 = Instantiate(enemypixSquare, attack3Potion.position, Quaternion.identity);
            //gameObject1.transform.GetComponent<Rigidbody2D>().AddForce((new Vector2(Random.Range(-0.5f, 0.5f), Random.Range(0.5f, 1f))).normalized * 40, ForceMode2D.Impulse);
            GameObject gameObject1 = ObjectPoolManager.Instance.TakeOutPool("enemypixSquare", enemypixSquare);
            gameObject1.transform.position = attack3Potion.position;
            gameObject1.transform.GetComponent<Rigidbody2D>().AddForce((new Vector2(Random.Range(-0.5f, 0.5f), Random.Range(0.5f, 1f))).normalized * 40, ForceMode2D.Impulse);
        }
    }

    public void PlayEndAnimation()
    {
        sceneAninationCanvas.GetComponent<Animator>().Play("end");
    }
}
