using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerAudio : MonoBehaviour
{
    AudioSource playerAudioSource;
    public AudioClip playerAttackAudio;
    public AudioClip usePotion;
    public AudioClip moveAudio;
    public AudioClip hurtAudio;
    public AudioClip dobgeAudio;
    public AudioClip basicPixAudio;

    private void Start()
    {
        playerAudioSource = GetComponent<AudioSource>();
    }

    public void playPlayerAttackAudio()
    {
        playerAudioSource.clip = playerAttackAudio;
        playerAudioSource.Play();
    }

    public void playUsePotionAudio()
    {
        playerAudioSource.clip = usePotion;
        playerAudioSource.Play();
    }

    public void playMoveAudio()
    {
        if (!playerAudioSource.isPlaying)
        {
            playerAudioSource.clip = moveAudio;
            playerAudioSource.Play();
        }
    }

    public void PauseMoveAudio()
    {
        if (playerAudioSource.clip == moveAudio)
        {
            playerAudioSource.clip = null;
        }
    }

    public void playHurtAudio()
    {
        playerAudioSource.clip = hurtAudio;
        playerAudioSource.Play();
    }

    public void playBadgeAudio()
    {
        playerAudioSource.clip = dobgeAudio;
        playerAudioSource.Play();
    }

    public void useBasicPix()
    {
        playerAudioSource.clip = basicPixAudio;
        playerAudioSource.Play();
    }
}
