using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class enemy : MonoBehaviour
{
    //属性
    public int HP;
    public int currHp;
    public float speed;
    public float currSpeed;
    public int atk;
    public float atkForce;


    Dictionary<StateTpye, IState> stateDictionary = new Dictionary<StateTpye, IState>();
    IState currState;
    [HideInInspector]public Animator animator;
    public Transform[] patrolPoints;
    public bool isChase;
    public Vector2 walktoward;
    public Vector2 toward;
    public new Rigidbody2D rigidbody;
    public bool onAttack;
    public float attackTime;//攻击间隔
    public bool isAttack;
    public bool isHurt;
    public ParticleSystem Particle;
    public bool isDeath;
    public ParticleSystem deadParticle;
    public ParticleSystem crashParticle;
    public Transform[] jumpPoint;
    public float jumpRayDistance;
    public float jumpForce;
    bool isJump;
    private void Start()
    {
        currSpeed = speed;
        currHp = HP;
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        stateDictionary.Add(StateTpye.Idle, new IdleState(this));
        stateDictionary.Add(StateTpye.Attack, new AttackState(this));
        stateDictionary.Add(StateTpye.Dead, new deadState(this));
        TranslateState(StateTpye.Idle); 
    }

    private void Update()
    {
        if (isDeath && currState != stateDictionary[StateTpye.Dead])
        {
            TranslateState(StateTpye.Dead);
        }

        if (!isDeath && !isHurt)
        {
            Jump();
        }

        currState.OnUpdate();
    }

    public void TranslateState(StateTpye state)
    {
        if (currState != null)
        {
            currState.OnExit();
        }
        currState = stateDictionary[state];
        currState.OnEnter();
    }


    public virtual void Attack()
    {
        animator.Play("attack");
        //crashParticle.Play();
        //onAttack = true;
        rigidbody.AddForce(toward * atkForce * 15);
    }

    public virtual void Hurt(int atk, Vector2 toward, float force)
    {
        if (!isDeath)
        {
            isHurt = true;
            currHp -= atk;
            rigidbody.AddForce(toward * force, ForceMode2D.Impulse);
            cameraShake.instance.Shake(GetComponent<CinemachineImpulseSource>(), toward, 1.5f);
            Invoke("ResetIsHurt", 0.5f);
            if (currHp <= 0)
            {
                Time.timeScale =0.1f;
                isDeath = true;
                deadParticle.Play();
                Invoke("ReturnTimeScale", 0.03f);
                return;
            }
            Particle.Play();
        }
    }

    void ReturnTimeScale()
    {
        Time.timeScale = 1;
    }

    void ResetIsHurt()
    {
        isHurt=false;
    }


    public void DestroyEnemy()
    {
        Destroy(transform.parent.gameObject);
    }

    void Jump()
    {
        if (jumpPoint == null || jumpPoint.Length < 2 ||
            jumpPoint[0] == null || jumpPoint[1] == null)
        {
            return;
        }

        Debug.DrawRay(jumpPoint[0].position, toward * jumpRayDistance, Color.red);
        if (!Physics2D.Raycast(jumpPoint[0].position, toward, jumpRayDistance, LayerMask.GetMask("collTilemap")) &&
            Physics2D.Raycast(jumpPoint[1].position, toward, jumpRayDistance, LayerMask.GetMask("collTilemap")))
        {
            isJump = true;
        }

        if (isJump)
        {
            rigidbody.AddForce(Vector2.up * jumpForce,ForceMode2D.Impulse);
            isJump = false;
        }
    }



}



public enum StateTpye
{
    Idle,Attack,Dead
}
