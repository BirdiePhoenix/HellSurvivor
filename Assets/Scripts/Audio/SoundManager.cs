using System;
using UnityEngine;
using Random = System.Random;


public enum SoundType
{
    PICKAXE,
    HIT,
    WALK,
    PICKUP,
    DEPOSIT
}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    
    [SerializeField] private SoundLibrary soundLibrary;
    private static SoundManager instance;
    private AudioSource sfx2DAudioSource; 

    private void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        sfx2DAudioSource = GetComponent<AudioSource>();
    }

    public void PlaySound3D(AudioClip clip, Vector3 pos)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, pos);
        }
    }

    public void PlaySound3D(SoundType sound, Vector3 pos /*float volume = 1*/)
    {
        AudioClip randomClip = soundLibrary.GetClipFromName(sound);
        PlaySound3D(soundLibrary.GetClipFromName(sound), pos);
    }

    public void PlaySound2D(SoundType sound)
    {
        sfx2DAudioSource.PlayOneShot(soundLibrary.GetClipFromName(sound));
    }
}