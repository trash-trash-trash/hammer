using UnityEngine;
using System.Collections;

public class HammerSwing : MonoBehaviour
{
    public Transform hammerTransform;


    public float pullBackDuration = 0.3f;
    public float slamDuration = 0.1f;
    public float returnDuration = 0.2f;

    public float swingCooldown = 1.5f;

    private Vector3 startEulerAngles = Vector3.zero;
    private Vector3 idleAngle = new Vector3(100f, 90f, 0f);
    private Vector3 pullbackAngle = new Vector3(0f, 0f, -60f);
    private Vector3 slamAngle = new Vector3(0f, 0f, 90f);

    private Coroutine rotationCoroutine;

    public bool rotating = false;

    public bool IsHammerRotating()
    {
        return rotating;
    }

    private void Awake()
    {
        hammerTransform.localRotation = Quaternion.Euler(
            startEulerAngles + idleAngle
        );
    }

    public void PullBack()
    {
        RotateToAngle(pullbackAngle,
            pullBackDuration
        );
    }

    public void SlamDown()
    {
        RotateToAngle(slamAngle,
            slamDuration
        );
    }

    public void ReturnToIdle()
    {
        RotateToAngle(idleAngle,
            returnDuration
        );
    }

    public void CoolDown()
    {
        RotateToAngle(startEulerAngles, swingCooldown);
    }

    private void RotateToAngle(Vector3 targetAngle, float duration)
    {
        if (rotationCoroutine != null)
            StopCoroutine(rotationCoroutine);

        rotationCoroutine = StartCoroutine(
            RotateRoutine(targetAngle, duration)
        );
    }

    private IEnumerator RotateRoutine(Vector3 targetAngle, float duration)
    {
        rotating = true;

        Vector3 startAngle = hammerTransform.localEulerAngles;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            Vector3 angle = new Vector3(
                Mathf.LerpAngle(startAngle.x, targetAngle.x, t),
                Mathf.LerpAngle(startAngle.y, targetAngle.y, t),
                Mathf.LerpAngle(startAngle.z, targetAngle.z, t)
            );

            hammerTransform.localRotation = Quaternion.Euler(angle);

            yield return null;
        }

        hammerTransform.localRotation = Quaternion.Euler(targetAngle);

        rotating = false;
        rotationCoroutine = null;
    }
}