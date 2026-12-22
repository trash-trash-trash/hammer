
using System.Collections;
using UnityEngine;

public class DoorSwitch : MonoBehaviour
{
    public Door door;
    public Health health;

    [Header("Switch Settings")]
    public float doorMoveDistance = 3f;
    public float moveDuration = 1f;
    public float resetDelay = 2f;

    [Header("References")]
    public Collider switchCollider;

    [Header("State")]
    public Door.DoorState currentState = Door.DoorState.Closed;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    
    public LineRenderer lineRenderer;

    private Coroutine moveCoroutine;

    public Color redMat = Color.red;
    public Color greenMat = Color.green;

    private void Awake()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.down * doorMoveDistance;

        currentState = Door.DoorState.Closed;
        
        lineRenderer.material.color = redMat;
    }

    private void OnEnable()
    {
        health.AnnounceIsAlive += CloseDoor;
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
        // Disable switch interaction.
        switchCollider.enabled = false;
        
        lineRenderer.material.color = greenMat;

        // Open the door.
        door.OpenDoor();

        // Move switch down.
        yield return MoveSwitch(closedPosition, openPosition);

        // Wait before resetting.
        yield return new WaitForSeconds(resetDelay);
        
        door.CloseDoor();

        // Move switch back up.
        yield return MoveSwitch(openPosition, closedPosition);
        
        lineRenderer.material.color = redMat;

        // Re-enable switch interaction.
        switchCollider.enabled = true;

        currentState = Door.DoorState.Closed;

        health.Res();
        
        moveCoroutine = null;
    }

    private IEnumerator MoveSwitch(Vector3 startPosition, Vector3 targetPosition)
    {
        currentState = Door.DoorState.Moving;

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
