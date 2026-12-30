using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using NaughtyAttributes;
// <copyright file="AudioManager.cs">
// Copyright (c) 2012 All Rights Reserved
// </copyright>
// <author>Jerry Krekels</author>
// <date>04/12/2023 </date>
public class AudioManager : Singleton<AudioManager>
{
    [Header("Volume Settings")]
    [Range(0, 1)]
    public float MusicVolume;
    [Range(0, 1)]
    public float GameVolume;

    [Header("AudioPool")]
    public AudioPool audioPool;

    [Foldout("Reference")]
    public Slider musicSlider;
    [Foldout("Reference")]
    public Slider gameSlider;

    void Start()
    {
        audioPool = AudioPool.Instance;
    }
    protected override void Awake()
    {
        base.Awake();

        Sounds.GetSounds();
    }
    private void OnEnable()
    {
        
    }
    public void UpdateAudioValues()
    {
        MusicVolume = musicSlider.value;
        GameVolume = gameSlider.value;
    }

    public AudioClip GetRandomAudioFromObjectArray(Object[] sounds)
    {
        if (sounds.Length <= 0)
        {
            Debug.LogError(sounds.ToString() + " array is empty!, no sound will be played");
            return null;
        }

        AudioClip randomSound = (AudioClip)sounds[Random.Range(0, sounds.Length)];
        return randomSound;
    }
    public AudioClip GetAudioFromObjectArray(Object[] sounds, string name)
    {
        if (sounds == null)
        {
            Debug.LogError("Sounds array is not initialized.");
            return null;
        }

        foreach (Object soundObject in sounds)
        {
            // Check if the object is an AudioClip and has the specified name
            if (soundObject is AudioClip audioClip && audioClip.name == name)
            {
                return audioClip;
            }
        }

        Debug.LogWarning("AudioClip with name " + name + " not found in the specified array.");
        return null;
    }

    public GameObject PlaySound(AudioClip clip, float Volume, string tag, Vector3 position, float pitch = 1, bool StopWhenClipEnds = default(bool), bool PlayNextClipWhenClipEnds = default(bool), AudioClip nextClip = default(AudioClip))
    {
        float _Volume = GameVolume * Volume;

        GameObject go = AudioPool.Instance.SpawnFromPool(tag, transform.position, Quaternion.identity);
        go.transform.position = position;
        AudioSource audiosource = go.GetComponent<AudioSource>();
        audiosource.clip = clip;
        audiosource.pitch = pitch;
        audiosource.volume = _Volume;
        audiosource.Play();

        if (StopWhenClipEnds == default(bool))
        {
            StartCoroutine(WaitForClipToEnd(clip.length, go));
        }
        if (PlayNextClipWhenClipEnds != default(bool))
        {
            StartCoroutine(PlayNextClipOnEnd(clip.length, go, nextClip, "GameMusic"));
        }
        return go;
    }

    public GameObject PlaySoundRandomPitch(AudioClip clip, float Volume, float minPitch, float maxPitch, string tag, Vector3 position, bool StopWhenClipEnds = default(bool))
    {
        float pitch = Random.Range(minPitch, maxPitch);
        GameObject go = PlaySound(clip, Volume, tag, position, pitch, StopWhenClipEnds);
        return go;
    }


    IEnumerator PlayNextClipOnEnd(float time, GameObject go, AudioClip nextClip, string tag)
    {

        yield return new WaitForSecondsRealtime(time);
        PlaySound(nextClip, 0.6f * MusicVolume, tag, Vector3.zero, 0, true);
    }
    IEnumerator WaitForClipToEnd(float time, GameObject go)
    {

        yield return new WaitForSecondsRealtime(time);
        go.SetActive(false);
    }

}
