using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyAudio : MonoBehaviour
{
    AudioSource audioSource;
    public AudioClip enemyCarshAudio;
    public AudioClip boomAudio;
    public AudioClip enemyAttackAudio;
    public AudioClip enemyAttackAudio2;
    public AudioClip enemyAttackAudio3;
    public AudioClip deadAudio;
    private void Start()
    {
        audioSource= GetComponent<AudioSource>();
    }

    public void playCarshAudio()
    {
        audioSource.clip = enemyCarshAudio;
        audioSource.Play();
    }

    public void playBoomAudio() 
    {
        audioSource.clip = boomAudio;
        audioSource.Play();
    }

    public void playattackAudio1()
    {
        audioSource.clip = enemyAttackAudio;
        audioSource.Play();
    }

    public void playerAttack2Audio() 
    {
        audioSource.clip = enemyAttackAudio2;
        audioSource.Play();
    }
    public void playAttack3Audio()
    {
        audioSource.clip = enemyAttackAudio3;
        audioSource.Play();
    }

    public void playDeadAudio()
    {
        audioSource.clip = deadAudio;
        audioSource.Play();
    }
}
