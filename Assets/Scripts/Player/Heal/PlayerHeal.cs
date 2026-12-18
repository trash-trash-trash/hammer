using System.Collections;
using UnityEngine;

public class PlayerHeal : MonoBehaviour
{
    public bool canChargeHeal = false;

    [Header("Heal Sphere")]
    public Transform healSphere;

    public Vector3 startingScale = Vector3.one;
    public Vector3 maximumScale = Vector3.one * 50f;

    public float growDuration = 5f;
    public float shrinkDuration = 1f;

    private Coroutine scaleRoutine;

    public void FlipCanChargeHeal(bool input)
    {
        canChargeHeal = input;
    }

    public void Grow()
    {
        if (scaleRoutine != null)
            StopCoroutine(scaleRoutine);

        healSphere.localScale = startingScale;
        scaleRoutine = StartCoroutine(ScaleSphere(
            startingScale,
            maximumScale,
            growDuration
        ));
    }

    public void Shrink()
    {
        if (scaleRoutine != null)
            StopCoroutine(scaleRoutine);

        scaleRoutine = StartCoroutine(ScaleSphere(
            healSphere.localScale,
            startingScale,
            shrinkDuration
        ));
    }
    
    public void PauseScaling()
    {
        if (scaleRoutine != null)
        {
            StopCoroutine(scaleRoutine);
            scaleRoutine = null;
        }

        StopAllCoroutines();
    }

    private IEnumerator ScaleSphere(Vector3 start, Vector3 end, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float percentage = Mathf.Clamp01(timer / duration);

            healSphere.localScale = Vector3.Lerp(start, end, percentage);

            yield return null;
        }

        healSphere.localScale = end;
        scaleRoutine = null;
    }

    public void Reset()
    {
        if (scaleRoutine != null)
            StopCoroutine(scaleRoutine);

        scaleRoutine = null;
        healSphere.localScale = startingScale;
    }
}