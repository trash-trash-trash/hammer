using UnityEngine;
using DG.Tweening;

public enum DOTWEENJump
{
    StartJump,
    EndJump,
    JumpOnce,
    JumpRepeat,
    Stop
}

public class DOTWEENJumpAnimation : MonoBehaviour
{
    public Transform visual;

    public float squashDuration = 0.15f;
    public float stretchDuration = 0.2f;
    public float landDuration = 0.15f;
    public float idleDuration = 0.5f;

    public Vector3 squashScale = new Vector3(1.2f, 0.7f, 1.2f);
    public Vector3 stretchScale = new Vector3(0.8f, 1.3f, 0.8f);

    private Vector3 originalScale;
    public Sequence jumpSequence;

    private void Awake()
    {
        originalScale = visual.localScale;
    }

    public void StartJump()
    {
        StopAnimation();

        jumpSequence = DOTween.Sequence();

        jumpSequence.Append(visual.DOScale(
            Vector3.Scale(originalScale, squashScale), squashDuration));

        jumpSequence.Append(visual.DOScale(
            Vector3.Scale(originalScale, stretchScale), stretchDuration));
    }

    public void LandJump()
    {
        StopAnimation();

        jumpSequence = DOTween.Sequence();

        jumpSequence.Append(visual.DOScale(
            Vector3.Scale(originalScale, squashScale), landDuration));

        jumpSequence.Append(visual.DOScale(
            originalScale, landDuration));
    }

    public void PlayJumpLoop()
    {
        StopAnimation();

        jumpSequence = DOTween.Sequence();

        jumpSequence.Append(visual.DOScale(
            Vector3.Scale(originalScale, squashScale), squashDuration));

        jumpSequence.Append(visual.DOScale(
            Vector3.Scale(originalScale, stretchScale), stretchDuration));

        jumpSequence.AppendInterval(idleDuration);

        jumpSequence.Append(visual.DOScale(
            Vector3.Scale(originalScale, squashScale), landDuration));

        jumpSequence.Append(visual.DOScale(
            originalScale, landDuration));

        jumpSequence.AppendInterval(idleDuration);

        jumpSequence.SetLoops(-1);
    }

    public void PlayJumpOnce()
    {
        StopAnimation();

        jumpSequence = DOTween.Sequence();

        jumpSequence.Append(visual.DOScale(
            Vector3.Scale(originalScale, squashScale), squashDuration));

        jumpSequence.Append(visual.DOScale(
            Vector3.Scale(originalScale, stretchScale), stretchDuration));

        jumpSequence.AppendInterval(idleDuration);

        jumpSequence.Append(visual.DOScale(
            Vector3.Scale(originalScale, squashScale), landDuration));

        jumpSequence.Append(visual.DOScale(
            originalScale, landDuration));

        jumpSequence.AppendInterval(idleDuration);
    }

    public void StopAnimation()
    {
        Debug.Log("Stopping animation");

        jumpSequence?.Kill();
        jumpSequence = null;

        visual.DOKill();
        visual.localScale = originalScale;
    }
}