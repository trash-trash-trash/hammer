using Anthill.AI;
using UnityEngine;

public class NailJumpAttackState : NailAntAIStateBase
{
    public float jumpHeight = 5f;
    public float jumpDuration = 2f;
    public float cooldown = 2f;

    [Header("Telegraph")]
    public float rotationSpeed = 360f;
    public float anticipationHopInterval = 0.8f;
    public int minAnticipationHops = 1;
    public int maxAnticipationHops = 3;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private float jumpTimer;
    private float cooldownTimer;
    private float anticipationTimer;

    private int anticipationHops;
    private int currentHop;

    private bool hasStartedLanding;
    private bool hasFinishedHop;

    private enum AttackPhase
    {
        Turning,
        Anticipating,
        Jumping,
        Cooldown
    }

    private AttackPhase phase;

    public override void Enter()
    {
        base.Enter();
        
        brain.SetJump(DOTWEENJump.Stop);
        brain.TriggerReaction(Reaction.AggroExclamation);

        cooldownTimer = 0f;
        jumpTimer = 0f;
        anticipationTimer = 0f;

        currentHop = 0;
        hasStartedLanding = false;
        hasFinishedHop = false;

        anticipationHops = Random.Range(
            minAnticipationHops,
            maxAnticipationHops + 1
        );

        phase = AttackPhase.Turning;


        Debug.Log("Nail: Turning to face player");
        Debug.Log("Nail: Anticipation hops: " + anticipationHops);
    }

    public override void Execute(float aDeltaTime, float aTimeScale)
    {
        base.Execute(aDeltaTime, aTimeScale);

        switch (phase)
        {
            case AttackPhase.Turning:
                TurnTowardsPlayer(aDeltaTime);
                break;

            case AttackPhase.Anticipating:
                brain.navMeshAgent.updateRotation = false;
                UpdateAnticipation(aDeltaTime);
                break;

            case AttackPhase.Jumping:
                brain.navMeshAgent.updateRotation = false;
                UpdateJump(aDeltaTime);
                break;

            case AttackPhase.Cooldown:
                brain.navMeshAgent.updateRotation = true;
                cooldownTimer -= aDeltaTime;
                break;
        }
    }

    private void TurnTowardsPlayer(float deltaTime)
    {
        Vector3 direction = brain.playerTransform.position - brain.transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude == 0f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        brain.transform.rotation = Quaternion.RotateTowards(
            brain.transform.rotation,
            targetRotation,
            rotationSpeed * deltaTime
        );

        if (Quaternion.Angle(brain.transform.rotation, targetRotation) < 2f)
        {
            phase = AttackPhase.Anticipating;
            StartAnticipationHop();
        }
    }

    private void StartAnticipationHop()
    {
        currentHop++;
        anticipationTimer = 0f;
        hasFinishedHop = false;

        Debug.Log("Nail: Anticipation hop " + currentHop);

        brain.SetJump(DOTWEENJump.StartJump);
    }

    private void UpdateAnticipation(float deltaTime)
    {
        anticipationTimer += deltaTime;

        // Start landing animation halfway through the hop.
        if (!hasFinishedHop && anticipationTimer >= anticipationHopInterval * 0.5f)
        {
            hasFinishedHop = true;
            brain.SetJump(DOTWEENJump.EndJump);
        }

        if (anticipationTimer >= anticipationHopInterval)
        {
            if (currentHop < anticipationHops)
            {
                StartAnticipationHop();
            }
            else
            {
                BeginAttack();
            }
        }
    }

    private void BeginAttack()
    {
        Debug.Log("Nail: Initiating jump attack");
        
        brain.TriggerReaction(Reaction.None);

        brain.nailAttack.TurnAttackOn();
        
        brain.SetJump(DOTWEENJump.StartJump);

        startPosition = brain.transform.position;
        targetPosition = brain.playerTransform.position;

        jumpTimer = 0f;
        phase = AttackPhase.Jumping;
    }

    private void UpdateJump(float deltaTime)
    {
        jumpTimer += deltaTime;

        float progress = Mathf.Clamp01(jumpTimer / jumpDuration);

        Vector3 position = Vector3.Lerp(startPosition, targetPosition, progress);

        position.y += 4f * jumpHeight * progress * (1f - progress);

        brain.transform.position = position;

        if (progress >= 1f)
        {
            OnLanded();
        }
    }

    private void OnLanded()
    {
        brain.transform.position = targetPosition;

        brain.inRangeToAttack = false;

        brain.SetJump(DOTWEENJump.EndJump);

        cooldownTimer = cooldown;
        phase = AttackPhase.Cooldown;

        Debug.Log("Nail: Landed! Cooldown started.");
        brain.attacking = false;
        brain.nailAttack.TurnAttackOff();
    }

    public override void Exit()
    {
        base.Exit();
        
        brain.inRangeToAttack = false;
        brain.attacking = false;
    }
}