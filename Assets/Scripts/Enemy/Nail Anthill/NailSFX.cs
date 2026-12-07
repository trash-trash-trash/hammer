using System;
using System.Collections.Generic;
using UnityEngine;

public enum NailSounds
{
    Confused,
    Happy,
    Attack,
    TakeDamage
}

public class NailSFX : MonoBehaviour
{
    public NailAntAIBrain brain;

    public AudioSource audioSource;

    public List<AudioClip> confusedClips = new List<AudioClip>();
    public List<AudioClip> happyClips = new List<AudioClip>();
    public List<AudioClip> attackClips = new List<AudioClip>();
    public List<AudioClip> takeDamageClips = new List<AudioClip>();

    private Dictionary<NailSounds, List<AudioClip>> soundDictionary;

    private void Awake()
    {
        soundDictionary = new Dictionary<NailSounds, List<AudioClip>>
        {
            { NailSounds.Happy, happyClips },
            { NailSounds.Attack, attackClips },
            { NailSounds.TakeDamage, takeDamageClips }
        };

        brain.AnnounceNailSound += MakeSound;
    }

    public void MakeSound(NailSounds sound)
    {
        if (!soundDictionary.TryGetValue(sound, out List<AudioClip> clips))
            return;

        if (clips == null || clips.Count == 0)
            return;

        AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Count)];

        audioSource.PlayOneShot(randomClip);
    }

    void OnDestroy()
    {
        brain.AnnounceNailSound -= MakeSound;
    }
}