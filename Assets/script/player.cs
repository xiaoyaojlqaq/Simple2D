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
    public int version = 1;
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

    [HideInInspector]public new Rigidbody2D rigidbody;
    [HideInInspector]public float horizon;
    [HideInInspector]public bool isCanJump;
    [Header("Jump Feel")]
    public float jumpBufferTime = 0.12f;
    public float coyoteTime = 0.08f;
    float jumpBufferTimer;
    float coyoteTimer;
    [HideInInspector]bool isAttack;
    [HideInInspector]public Animator animator;
    //攻击僵直
    [HideInInspector]public bool AttackRigidity;
    public static Vector2 toward;
    public float attackForce;
    public static Transform playerTrans;
    [HideInInspector]bool isHurt;
    public CinemachineImpulseSource cinemachineImpulseSource;
    public new ParticleSystem particleSystem;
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
        if (playerData == null)
        {
            playerData = new PlayerData();
        }

        if (!isInBeginnerScene)
        {
            PlayerData savedPlayerData = SaveSystem.ReadData<PlayerData>("playerData");
            if (savedPlayerData != null)
            {
                playerData = savedPlayerData;
                currHP = Mathf.Clamp(playerData.currHP, 1, HP);
                transform.position = playerData.playerPos;
            }
        }

        playerData.currHP = currHP;
        playerData.playerPos = transform.position;
        PauseManager.saveButton += SavePlayerData;
    }

    // Update is called once per frame
    void Update()
    {
        InputTrigger();
        UpdateJumpTimers();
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
        if (jumpBufferTimer > 0f && (isCanJump || coyoteTimer > 0f))
        {
            float moveVelocity = rigidbody.velocity.x;
            float takeoffVelocity = currJumpForce * Time.fixedDeltaTime;
            rigidbody.velocity = new Vector2(moveVelocity, takeoffVelocity);
            rigidbody.drag = 0f;
            isCanJump = false;
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        if (isCanJump || isDodge)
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
        if (isDead || isHurt || atk < 0)
        {
            return;
        }

        bool isPentagonActive = RigidPentagonObject != null && RigidPentagonObject.activeInHierarchy;
        if (!isUseStableTriangleSkill && !isUseSharptriangleSkill && !isPentagonActive && !isDodge)
        {
            isHurt = true;
            currHP = Mathf.Max(0, currHP - atk);
            if (currHP <= 0)
            {
                isDead = true;
                animator.Play("dead");
            }
            playerAudio.playHurtAudio();
            rigidbody.AddForce(toward1 * force, ForceMode2D.Impulse);
            if (particleSystem != null)
            {
                if (toward1 == Vector2.left)
                {
                    particleSystem.transform.localScale = new Vector3(1, 1, 1);
                }
                else
                {
                    particleSystem.transform.localScale = new Vector3(-1, 1, 1);
                }

                particleSystem.Play();
            }

            if (cameraShake.instance != null && cinemachineImpulseSource != null)
            {
                cameraShake.instance.Shake(cinemachineImpulseSource, toward1, atk);
            }
            Invoke("resetIsHurt", 0.5f);
        }
        else if (isPentagonActive)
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
        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        isAttack = Input.GetMouseButton(0) && !pointerOverUI;
    }

    void UpdateJumpTimers()
    {
        if (!isDead && isMove && Time.timeScale > 0f &&
            Input.GetKeyDown(KeyCode.Space))
        {
            jumpBufferTimer = jumpBufferTime;
        }
        else
        {
            jumpBufferTimer -= Time.deltaTime;
        }

        if (isCanJump)
        {
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer);
        coyoteTimer = Mathf.Max(0f, coyoteTimer);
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
        if (!canDodge && dobgeImage != null)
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
        if (dobgeImage != null)
        {
            dobgeImage.fillAmount = 1;
        }
        canDodge = true;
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
