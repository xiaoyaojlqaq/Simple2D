using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
[Serializable]
public class PlayerData
{
    public Vector2 playerPos;
    public int currHP;
}
public class player : MonoBehaviour
{

    //属性
    [SerializeField] public PlayerData playerData;
    public float speed;
    [HideInInspector]public float currSpeed;
    [HideInInspector]public float currJumpForce;
    public float jumpForce;
    public int HP;
    public int currHP;
    public int atk;
    public int currAtk;
    public float atkForce;

    [HideInInspector]public Rigidbody2D rigidbody;
    [HideInInspector]public float horizon;
    [HideInInspector]public bool isCanJump;
    [HideInInspector]bool isAttack;
    [HideInInspector]public Animator animator;
    //攻击僵直
    [HideInInspector]public bool AttackRigidity;
    public static Vector2 toward;
    public float attackForce;
    public static Transform playerTrans;
    [HideInInspector]bool isHurt;
    public CinemachineImpulseSource cinemachineImpulseSource;
    public ParticleSystem particleSystem;
    bool isUseStableTriangleSkill;
    [HideInInspector]public bool isUseSharptriangleSkill;
    public ParticleSystem crashParticle;
    public GameObject RigidPentagonObject;
    public playerAudio playerAudio;
    public bool canDodge;
    Vector2 mouseToward;
    Vector2 mousePos;
    public float dobgeTime;
    public bool isDodge;
    public Image dobgeImage;
    float dobgeTimer;
    public baiscPixSkill baiscPixSkill;
    bool isDead;
    public bool isMove;
    public GameObject deadCanvas;

    public bool isInBeginnerScene;
    //public ParticleSystem dobgeParticle;
    // Start is called before the first frame update
    void Start()
    {
        isMove= true;
        isDead = false;
        currAtk=atk;
        currSpeed = speed;
        currJumpForce = jumpForce;
        currHP = HP;
        playerTrans = this.transform;
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        canDodge = true;
        if (!isInBeginnerScene)
        {
            if (SaveSystem.ReadData<PlayerData>("playerData") != null)
            {
                playerData = SaveSystem.ReadData<PlayerData>("playerData");
                currHP = playerData.currHP;
                transform.position = playerData.playerPos;
            }
        }
        PauseManager.saveButton += SavePlayerData;
    }

    // Update is called once per frame
    void Update()
    {
        InputTrigger();
        if (!isDead&&isMove)
        {
            Dodge();
        }
    }

    private void FixedUpdate()
    {
        if (!isDead && isMove)
        {
            attack();
            if (!AttackRigidity && !isUseStableTriangleSkill && !isUseSharptriangleSkill)
            {
                Jump();
                Move();
            }
        }
        //InputTrigger();
    }

    private void OnDisable()
    {
        PauseManager.saveButton -= SavePlayerData;
    }
    private void Move()
    {
        if (Mathf.Abs(horizon) > 0.05)
        {
            if (!isHurt && !isDodge)
            {
                rigidbody.velocity = new Vector2(horizon * currSpeed, rigidbody.velocity.y);
                playerAudio.playMoveAudio();
            }

            if (!isAttack)
            {
                if (horizon > 0)
                {
                    transform.localScale = new Vector3(1, 1, 1);
                    toward = Vector2.right;
                }
                else if (horizon < 0)
                {
                    transform.localScale = new Vector3(-1, 1, 1);
                    toward = Vector2.left;
                }
            }
        }
        else
        {
            if (isCanJump)
            {
                rigidbody.drag = 10;
            }
            playerAudio.PauseMoveAudio();
        }
        //playerData.playerPos = transform.position;
    }

    void Jump()
    {
        if (isCanJump && Input.GetKey(KeyCode.Space))
        {
            rigidbody.AddForce(currJumpForce * Vector2.up);
        }
        if (isCanJump||isDodge)
        {
            rigidbody.drag = 10;
        }
        else 
        {
            rigidbody.drag = 0;
        }
    }

    void attack()
    {
        if (isAttack)
        {
            if (mouseToward == Vector2.right)
            {
                transform.localScale = new Vector3(1, 1, 1);
                toward = Vector2.right;
            }
            else if (mouseToward == Vector2.left)
            {
                transform.localScale = new Vector3(-1, 1, 1);
                toward = Vector2.left;
            }
        }
        animator.SetBool("isAttack", isAttack);
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("attack"))
        {
            AttackRigidity = true;
            rigidbody.drag = 10;

        }
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("attack"))
        {
            AttackRigidity = false;
        }
    }

    public void AttackAddForce()
    {
        rigidbody.AddForce(toward * attackForce, ForceMode2D.Impulse);
    }

    public void RecoverHP(int HealingValue)
    {
        currHP = Mathf.Clamp(currHP + HealingValue, 0, HP);
    }

    public void Hurt(int atk, Vector2 toward1, float force)
    {
        if (!isUseStableTriangleSkill && !isUseSharptriangleSkill && !RigidPentagonObject.activeInHierarchy && !isDodge)
        {
            isHurt = true;
            currHP -= atk;
            if (currHP <= 0)
            {
                isDead = true;
                animator.Play("dead");
            }
            playerAudio.playHurtAudio();
            rigidbody.AddForce(toward1 * force, ForceMode2D.Impulse);
            if (toward1 == Vector2.left)
            {
                particleSystem.transform.localScale = new Vector3(1, 1, 1);
            }
            else
            {
                particleSystem.transform.localScale = new Vector3(-1, 1, 1);
            }

            particleSystem.Play();
            cameraShake.instance.Shake(cinemachineImpulseSource, toward1, atk);
            Invoke("resetIsHurt", 0.5f);
        }
        else if (RigidPentagonObject.activeInHierarchy)
        {
            Time.timeScale = 0.3f;
            Time.timeScale += Time.deltaTime * 0.1f;
            RigidPentagonObject.SetActive(false);
            Invoke("ReturnTimeScale", 0.1f);
        }
        else 
        {
            Time.timeScale = 0.3f;
            Time.timeScale += Time.deltaTime * 0.1f;
            Invoke("ReturnTimeScale", 0.1f);
        }
    }

    void ReturnTimeScale()
    {
        Time.timeScale = 1;
    }
    void InputTrigger()
    {
        horizon = Input.GetAxis("Horizontal");
        isAttack = Input.GetMouseButton(0) && !EventSystem.current.IsPointerOverGameObject();
    }

    void resetIsHurt()
    {
        isHurt = false;
    }

    public void ResetAnimation()
    {
        animator.Play("idle");
    }

    public void UseStableTriangleSkill()
    {
        isUseStableTriangleSkill = !isUseStableTriangleSkill;
    }
    public void UseSharptriangleSkill()
    {
        isUseSharptriangleSkill = !isUseSharptriangleSkill;
    }

    void Dodge()
    {
        if (Camera.main == true)
        {
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        if (mousePos.x > transform.position.x)
        {
            mouseToward = Vector2.right;
            //dobgeParticle.GetComponent<Transform>().localScale=new Vector3(1, 1, 1);
        }
        else if (mousePos.x < transform.position.x)
        {
            mouseToward = Vector2.left;
            //dobgeParticle.GetComponent<Transform>().localScale=new Vector3(-1, 1, 1);
        }
        if (Input.GetMouseButtonDown(1))
        {
            if (canDodge)
            {
                canDodge = false;
                isDodge = true;

                playerAudio.playBadgeAudio();
                rigidbody.AddForce(mouseToward * 25f, ForceMode2D.Impulse);
                //dobgeParticle.Play(); 
                Invoke("resetIsDodge", 0.4f);
                StartCoroutine(dobgeTimer1());

            }

        }
        if (!canDodge)
        {
            dobgeTimer += Time.deltaTime;
            dobgeImage.fillAmount = (float)(dobgeTimer / dobgeTime);
        }
    }


    void resetIsDodge()
    {
        isDodge = false;
    }
    IEnumerator dobgeTimer1()
    {
        dobgeTimer = 0;
        yield return new WaitForSeconds(dobgeTime);
        dobgeImage.fillAmount = 1;
        canDodge = true;
        StopCoroutine(dobgeTimer1());
    }

    public void useBasicPixSkill()
    {
        baiscPixSkill.Use2();
        playerAudio.useBasicPix();
    }
    public void OpenDeadCanvas()
    {
        deadCanvas.SetActive(true);
    }


    public void SavePlayerData()
    {
        playerData.currHP = currHP;
        playerData.playerPos = transform.position;
        SaveSystem.SaveData("playerData", playerData);
        Debug.Log("playerData保存成功");
    }
}
