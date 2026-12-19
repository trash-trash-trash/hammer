using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioClipPlayer : MonoBehaviour
{
    public float baseVolume = 1f;

    [Header("Pitch Variation")]
    [Range(0f, 1f)]
    public float pitchChance = 0.3f;

    public float pitchVariation = 0.1f;

    [Header("Volume")]
    public float volumeReduction = 0.7f;

    private List<AudioSource> playingSources = new List<AudioSource>();

    public void PlayClip(AudioClip clip)
    {
        // Remove any finished sources
        playingSources.RemoveAll(source => source == null);

        // Create new AudioSource
        AudioSource source = gameObject.AddComponent<AudioSource>();

        source.clip = clip;

        // Reduce volume based on number of overlapping clips
        int count = playingSources.Count + 1;

        source.volume = baseVolume / Mathf.Pow(count, volumeReduction);

        // Random pitch variation
        source.pitch = 1f;

        source.pitch = 1f + Random.Range(-pitchVariation, 0f);

        // Add to playing list
        playingSources.Add(source);

        // Play
        source.Play();

        // Clean up when finished
        StartCoroutine(RemoveWhenFinished(source));
    }

    private IEnumerator RemoveWhenFinished(AudioSource source)
    {
        yield return new WaitWhile(() => source != null && source.isPlaying);

        playingSources.Remove(source);

        if (source != null)
            Destroy(source);
    }
}