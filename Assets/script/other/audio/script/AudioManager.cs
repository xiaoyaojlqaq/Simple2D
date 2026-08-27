using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    AudioSource AudioSource1;
    public AudioClip crashAudio; 
    public AudioClip pressButtonAudio;
    public AudioClip poisonAudio;
    private void Awake()
    {
        if(instance==null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        AudioSource1 = gameObject.AddComponent<AudioSource>();
    }

    public void playCrashAudio()
    {
        AudioSource1.clip = crashAudio;
        AudioSource1.Play();
    }

    public void playPressButtonAudio()
    {
        AudioSource1.clip = pressButtonAudio;
        AudioSource1.Play();
    }

    public void playPoisonAudio()
    {
        AudioSource1.clip = poisonAudio;
        AudioSource1.Play();
    }
}
