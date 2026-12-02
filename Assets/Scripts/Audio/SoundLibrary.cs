using UnityEngine;
using System;
using FMOD;
using Random = System.Random;

public class SoundLibrary : MonoBehaviour
{
    public SoundsSO SO;
    [SerializeField] private SoundList[] soundLists;

    public AudioClip GetClipFromName(SoundType sound)
    {
        SoundList soundList = SO.sounds[(int)sound];
        AudioClip[] clips = soundList.Sounds;
        foreach (var sounds in SO.sounds) 
        {
            if (sounds.name == sound.ToString())
            {
                return soundList.Sounds[UnityEngine.Random.Range(0, clips.Length)];
            }
        }

        return null;
    }
#if UNITY_EDITOR
    private void OnEnable()
    {
        string[] names = Enum.GetNames(typeof(SoundType));
        Array.Resize(ref soundLists, names.Length);
        for (int i = 0; i < soundLists.Length; i++)
        {
            soundLists[i].name = names[i];
        }
    }
#endif
}

[Serializable]
public struct SoundList
{
    public AudioClip[] Sounds { get => sounds; }
    [HideInInspector] public string name;
    [SerializeField] private AudioClip[] sounds;
}
