using System;
using UnityEngine;
using DG.Tweening;

public class HammerShake : MonoBehaviour
{
    public HammerBrain hammerBrain;

    [Header("Target")] public Transform target;

    [Header("Vibration")] public float positionStrength = 0.3f;
    public float rotationStrength = .1f;
    public float vibrationDuration = 0.08f;

    [Header("Power Pulse")] public float scaleStrength = 0.08f;
    public float pulseDuration = 1f;

    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    private Sequence vibrationSequence;

    private void Awake()
    {
        if (target == null)
            target = transform;

        originalPosition = target.localPosition;
        originalRotation = target.localRotation;
        originalScale = target.localScale;

        hammerBrain.AnnounceHammerState += ShakeHammer;
    }

    private void ShakeHammer(HammerState hammerState)
    {
        if (hammerState == HammerState.Charge)
            StartPowerUp();
        else if (hammerState == HammerState.Cooldown)
            PlayOnce();
        else
            StopPowerUp();
    }

    public void StartPowerUp()
    {
        StopPowerUp();

        vibrationSequence = CreateVibrationSequence();
        vibrationSequence.SetLoops(-1);
    }

    public void PlayOnce()
    {
        StopPowerUp();

        vibrationSequence = CreateVibrationSequence();

        vibrationSequence.OnComplete(() => { vibrationSequence = null; });
    }

    private Sequence CreateVibrationSequence()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(
            target.DOShakePosition(
                vibrationDuration,
                positionStrength,
                40,
                90,
                false,
                true
            ).SetEase(Ease.Linear)
        );

        sequence.Join(
            target.DOShakeRotation(
                vibrationDuration,
                new Vector3(
                    rotationStrength,
                    rotationStrength,
                    rotationStrength
                ),
                40,
                90,
                false
            ).SetEase(Ease.Linear)
        );

        sequence.Join(
            target.DOPunchScale(
                originalScale * scaleStrength,
                pulseDuration,
                8,
                1f
            )
        );

        return sequence;
    }

    public void StopPowerUp()
    {
        if (vibrationSequence != null)
        {
            vibrationSequence.Kill();
            vibrationSequence = null;
        }

        target.DOKill();

        target.localPosition = originalPosition;
        target.localRotation = originalRotation;
        target.localScale = originalScale;
    }

    private void OnDestroy()
    {
        hammerBrain.AnnounceHammerState -= ShakeHammer;
    }
}