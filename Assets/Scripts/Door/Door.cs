using UnityEngine;
using System.Collections;

public enum DoorState
{
    Open,
    Closed,
    Moving
}

public class Door : MonoBehaviour
{
    public enum MoveDirection
    {
        Left,
        Right,
        Up,
        Down
    }

    [Header("Door Settings")] public float doorMoveDistance = 3f;
    public float moveDuration = 1f;
    public MoveDirection moveDirection = MoveDirection.Left;

    [Header("References")] public Collider doorCollider;

    [Header("State")] public DoorState currentState = DoorState.Closed;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    private Coroutine moveCoroutine;

    private void Awake()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + GetMoveDirection() * doorMoveDistance;

        currentState = DoorState.Closed;

        if (doorCollider != null)
            doorCollider.enabled = true;
    }

    private Vector3 GetMoveDirection()
    {
        switch (moveDirection)
        {
            case MoveDirection.Left:
                return Vector3.left;
            case MoveDirection.Right:
                return Vector3.right;
            case MoveDirection.Up:
                return Vector3.up;
            case MoveDirection.Down:
                return Vector3.down;
            default:
                return Vector3.left;
        }
    }

    public void OpenDoor()
    {
        if (currentState != DoorState.Closed)
            return;

        doorCollider.enabled = true;
        
        moveCoroutine = StartCoroutine(
            MoveDoor(closedPosition, openPosition, DoorState.Open)
        );
    }

    public void CloseDoor()
    {
        if (currentState != DoorState.Open)
            return;
        
        doorCollider.enabled = false;
        
        moveCoroutine = StartCoroutine(
            MoveDoor(openPosition, closedPosition, DoorState.Closed)
        );
    }

    private IEnumerator MoveDoor(
        Vector3 startPosition,
        Vector3 targetPosition,
        DoorState targetState)
    {
        currentState = DoorState.Moving;

        // Enable collider while the door is moving.
        if (doorCollider != null)
            doorCollider.enabled = true;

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

        currentState = targetState;

        // Disable collider when fully open.
        if (doorCollider != null)
            doorCollider.enabled = (targetState == DoorState.Closed);

        moveCoroutine = null;
    }
}