using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class MainMenuAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] AudioClip[] giantClips;
    [SerializeField] AudioClip[] victimClips;
    [SerializeField] AudioClip pissClip;

    [Header("Audio Sources")]
    [SerializeField] AudioSource pissSource;
    [SerializeField] AudioSource giantSource;
    [SerializeField] AudioSource[] victimSources;

    void Start()
    {
        PlayPissSound();
        StartCoroutine(RandomPissSound());
    }

    void PlayPissSound()
    {
        pissSource.clip = pissClip;
        pissSource.Play();
    }

    void PlayRandomSound()
    {
        if (Random.Range(0, 100) > 80)
        {
            giantSource.clip = giantClips[Random.Range(0, giantClips.Length)];
            giantSource.Play();
            return;
        }
        var victimSource = victimSources[Random.Range(0, victimSources.Length)];
        victimSource.clip = victimClips[Random.Range(0, victimClips.Length)];
        victimSource.Play();
    }

    IEnumerator RandomPissSound()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(3, 6));
            PlayRandomSound();
        }
    }
}
