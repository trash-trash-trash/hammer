using UnityEngine;

public class HammerSFX : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip hammerBoom;

    public HammerAttack hammerAttack;

    public void OnEnable()
    {
        hammerAttack.AnnounceHammerHit += PlayBoom;
    }

    private void PlayBoom()
    {
        audioSource.PlayOneShot(hammerBoom);
    }

    void OnDisable()
    {
        hammerAttack.AnnounceHammerHit -= PlayBoom;
    }
}
