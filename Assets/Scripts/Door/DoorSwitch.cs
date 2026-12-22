using System;
using System.Collections;
using UnityEngine;

public class DoorSwitch : MonoBehaviour
{
    public Door door;
    public Health health;

    public Transform targetTransform;

    [Header("Switch Settings")] public float doorMoveDistance = 3f;
    public float moveDuration = 1f;
    public float resetDelay = 2f;

    public Collider switchCollider;

    public DoorState currentState = DoorState.Closed;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    public LineRenderer lineRenderer;

    public Color redMat = Color.red;
    public Color greenMat = Color.green;

    public bool switchActive = false;

    private Coroutine moveCoroutine;

    public event Action<bool> AnnounceSwitchActive;

    private void Awake()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.down * doorMoveDistance;

        currentState = DoorState.Closed;

        lineRenderer.material.color = redMat;
    }

    private void OnEnable()
    {
        health.AnnounceIsAlive += CloseDoor;
    }

    public void FlipSwitchActive(bool input)
    {
        switchActive = input;
        AnnounceSwitchActive?.Invoke(switchActive);
    }

    private void CloseDoor(bool isAlive)
    {
        if (!isAlive && moveCoroutine == null)
        {
            moveCoroutine = StartCoroutine(ResetSwitch());
        }
    }

    private IEnumerator ResetSwitch()
    {
        FlipSwitchActive(true);
        
        // Disable switch interaction.
        switchCollider.enabled = false;
        lineRenderer.material.color = greenMat;

        // Move switch down.
        yield return MoveSwitch(closedPosition, openPosition);

        // Open the door.

        // Wait before resetting.
        yield return new WaitForSeconds(resetDelay);

        FlipSwitchActive(false);

        // Move switch back up.
        yield return MoveSwitch(openPosition, closedPosition);

        lineRenderer.material.color = redMat;

        // Re-enable switch interaction.
        switchCollider.enabled = true;

        currentState = DoorState.Closed;

        health.Res();

        moveCoroutine = null;
    }

    private IEnumerator MoveSwitch(Vector3 startPosition, Vector3 targetPosition)
    {
        currentState = DoorState.Moving;

        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / moveDuration);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        transform.position = targetPosition;
    }

    private void OnDisable()
    {
        health.AnnounceIsAlive -= CloseDoor;
    }
}