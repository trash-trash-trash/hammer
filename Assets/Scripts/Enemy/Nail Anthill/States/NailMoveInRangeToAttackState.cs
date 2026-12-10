using Anthill.AI;
using UnityEngine;
using UnityEngine.AI;

public class NailMoveInRangeToAttackState : NailAntAIStateBase
{
    public float playerRadius = 5f;
    public float arrivalDistance = 0.5f;

    public Color circleColor = Color.yellow;
    public Color directionColor = Color.blue;
    public Color destinationColor = Color.green;

    private bool hasDestination;
    private bool hasDebugDestination;

    private Vector3 debugDirection;
    private Vector3 debugDestination;

    public override void Enter()
    {
        base.Enter();

        Debug.Log("Nail: Entered MoveInRangeToAttackState");

        hasDestination = false;
        hasDebugDestination = false;

        // Check whether we are already close enough to attack.
        if (IsWithinAttackRange())
        {
            Debug.Log("Nail: Already within attack range");

            OnArrived();
            return;
        }

        // Only search for a destination if we are too far away.
        PickDestination();
    }

    private bool IsWithinAttackRange()
    {
        Vector3 direction = brain.transform.position -
                            brain.playerTransform.position;

        direction.y = 0f;

        return direction.magnitude <= playerRadius;
    }

    private void PickDestination()
    {
        Debug.Log("Nail: Searching for destination");

        Vector3 directionToNail = brain.transform.position -
                                  brain.playerTransform.position;

        directionToNail.y = 0f;

        if (directionToNail.sqrMagnitude == 0f)
            directionToNail = Vector3.forward;

        directionToNail.Normalize();

        debugDirection = directionToNail;

        for (int i = 0; i < 20; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle;

            Vector3 randomDirection = new Vector3(
                randomCircle.x, 0f, randomCircle.y
            );

            Vector3 direction = Vector3.Slerp(
                randomDirection,
                directionToNail,
                0.7f
            ).normalized;

            Vector3 randomPoint = brain.playerTransform.position +
                                  direction * playerRadius;

            if (!NavMesh.SamplePosition(
                    randomPoint,
                    out NavMeshHit hit,
                    2f,
                    NavMesh.AllAreas))
                continue;

            if (brain.navMeshAgent.SetDestination(hit.position))
            {
                hasDestination = true;

                debugDestination = hit.position;
                hasDebugDestination = true;

                Debug.Log("Nail: Destination selected: " + hit.position);

                return;
            }
        }

        Debug.LogWarning("Nail: Could not find a valid destination");
    }

    public override void Execute(float aDeltaTime, float aTimeScale)
    {
        base.Execute(aDeltaTime, aTimeScale);

        // Already close enough? Start attacking.
        if (IsWithinAttackRange())
        {
            hasDestination = false;
            brain.navMeshAgent.ResetPath();

            OnArrived();
            return;
        }

        if (!hasDestination)
            return;

        if (brain.navMeshAgent.pathPending)
            return;

        if (brain.navMeshAgent.remainingDistance <= arrivalDistance)
        {
            hasDestination = false;

            Debug.Log("Nail: Arrived at destination");

            OnArrived();
        }
    }


    private void OnArrived()
    {
        brain.attacking = true;
        brain.inRangeToAttack = true;
    }

    private void OnDrawGizmos()
    {
        if (brain == null || brain.playerTransform == null)
            return;

        Vector3 playerPosition = brain.playerTransform.position;

        // Search circle
        Gizmos.color = circleColor;
        DrawCircle(playerPosition, playerRadius);

        // Preferred direction
        Gizmos.color = directionColor;
        Gizmos.DrawLine(
            playerPosition,
            playerPosition + debugDirection * playerRadius
        );

        // Selected destination
        if (hasDebugDestination)
        {
            Gizmos.color = destinationColor;
            Gizmos.DrawSphere(debugDestination, 0.2f);

            Gizmos.color = Color.red;
            Gizmos.DrawLine(brain.transform.position, debugDestination);
        }
    }

    private void DrawCircle(Vector3 center, float radius)
    {
        int segments = 50;

        for (int i = 0; i < segments; i++)
        {
            float angle1 = i * Mathf.PI * 2f / segments;
            float angle2 = (i + 1) * Mathf.PI * 2f / segments;

            Vector3 point1 = center + new Vector3(
                Mathf.Cos(angle1) * radius,
                0f,
                Mathf.Sin(angle1) * radius
            );

            Vector3 point2 = center + new Vector3(
                Mathf.Cos(angle2) * radius,
                0f,
                Mathf.Sin(angle2) * radius
            );

            Gizmos.DrawLine(point1, point2);
        }
    }
}