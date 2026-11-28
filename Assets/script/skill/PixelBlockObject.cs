using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PixelBlockObject : MonoBehaviour
{
    public bool isDamaged;
    public bool isSoft;
    public GameObject fragment;
    int reboundNumb;
    public float time;
    public bool isBosspixSquare;
    bool isReturned;

    private void Start()
    {
        print(1);
    }
    private void OnEnable()
    {
        isReturned = false;
        reboundNumb = 0;
        CancelInvoke();

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.velocity = Vector2.zero;
            body.angularVelocity = 0f;
        }

        if (!isBosspixSquare)
            Destroy(gameObject, time);
        else Invoke("PutInPool", time);
        print(2);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDamaged)
        {
            for (int i = 0; i <= 5; i++)
            {
                GameObject gameObject = Instantiate(fragment, transform.position, Quaternion.identity);
                gameObject.GetComponent<Rigidbody2D>().AddForce((new Vector2(Random.Range(-1f, 1f), Random.Range(0.02f, 1f))).normalized * 20, ForceMode2D.Impulse);
            }
        }
        if (isSoft)
        {
            return;
        }
        try
        {
            AudioManager.instance.playCrashAudio();
        }
        catch
        {

        }
        
        if (collision.CompareTag("player"))
        {
            if (collision.GetComponentInParent<player>().isDodge || collision.GetComponentInParent<player>().isUseSharptriangleSkill)
                return;
        }
        if (!isBosspixSquare) Destroy(gameObject);
        else Invoke("PutInPool", time);

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isSoft)
        {
            reboundNumb++;
            AudioManager.instance.playCrashAudio();
            if (reboundNumb >= 4)
            {
                AudioManager.instance.playCrashAudio();
                if (!isBosspixSquare) Destroy(gameObject);
                else Invoke("PutInPool", time);
            }
        }
    }

    public void PutInPool()
    {
        if (isReturned || !isBosspixSquare || !gameObject.activeSelf)
        {
            return;
        }

        isReturned = true;
        CancelInvoke();
        ObjectPoolManager.Instance.PutInPool("enemypixSquare", gameObject);
    }
}
