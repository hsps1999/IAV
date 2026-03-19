using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{

    public static AudioManager instance;

    public AudioClip[] musicSounds, sfxSounds;
    public AudioSource musicSource, sfxSource;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
        PlayMusic(musicSounds[0]);
    }

    public void PlayMusic(AudioClip audioClip)
    {
        AudioClip s = Array.Find(musicSounds, x => x == audioClip);
        if(s == null)
        {
            Debug.Log("Som não encontrado");
        }
        else
        {
            musicSource.clip = s;
            musicSource.Play();

        }
    }

    public void MusicVolume(float volume)
    {
        musicSource.volume = volume;
    }


    public void PlaySFX(string name)
    {
        AudioClip s = Array.Find(sfxSounds, x => x.name == name);
        if (s == null)
        {
            Debug.Log("Som não encontrado");
        }
        else
        {
            sfxSource.PlayOneShot(s);

        }
    }
}
