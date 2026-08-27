using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boomObejct : MonoBehaviour
{
    Animator animator;
    public int atk;
    public float force;
    Vector2 toward;
    CinemachineImpulseSource ImpulseSource;
    public AudioClip boomAudio;
    public AudioClip throwAudio;
    AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        ImpulseSource = GetComponent<CinemachineImpulseSource>();
        animator = GetComponent<Animator>();
    }

    public void shake()
    {
        cameraShake.instance.Shake(ImpulseSource, Vector2.up, 6);
    }

    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            if (transform.position.x > collision.transform.position.x)
            {
                toward = Vector2.left;
            }
            else
            {
                toward = Vector2.right;
            }
            collision.GetComponentInParent<enemy>().Hurt(atk, toward, force);
        }
    }

    public void PlaythrowAudio()
    {
        audioSource.clip = throwAudio;
        audioSource.Play();
    }

    public void playBoomAudio()
    {
        audioSource.clip = boomAudio;
        audioSource.Play();
    }
}
