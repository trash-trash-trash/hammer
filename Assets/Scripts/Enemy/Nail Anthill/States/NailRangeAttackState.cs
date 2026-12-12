
using System;
using Anthill.AI;
using UnityEngine;
using Random = UnityEngine.Random;

public class NailRangeAttackState : NailAntAIStateBase
{
    [Header("Attack")]
    public float rotationSpeed = 360f;
    public float shotCooldown = 1f;
    public int minShots = 1;
    public int maxShots = 3;

    public int shotsToFire;
    public int shotsFired;

    public float cooldownTimer;

    [Serializable]
    
    public enum AttackPhase
    {
        Turning,
        Shooting,
        Cooldown,
        Finished
    }

    public AttackPhase phase;

    public override void Enter()
    {
        base.Enter();

        brain.attacking = true;
        brain.inRangeToAttack = true;

        brain.TriggerReaction(Reaction.AggroExclamation);

        shotsToFire = Random.Range(minShots, maxShots + 1);
        shotsFired = 0;

        cooldownTimer = 0f;

        phase = AttackPhase.Turning;

        Debug.Log("Nail: Range attack - " + shotsToFire + " shots");
    }

    public override void Execute(float aDeltaTime, float aTimeScale)
    {
        base.Execute(aDeltaTime, aTimeScale);

        switch (phase)
        {
            case AttackPhase.Turning:
                TurnTowardsPlayer(aDeltaTime);
                break;

            case AttackPhase.Shooting:
                Shoot();
                break;

            case AttackPhase.Cooldown:
                cooldownTimer -= aDeltaTime;

                if (cooldownTimer <= 0f)
                {
                    phase = AttackPhase.Turning;
                }
                break;

            case AttackPhase.Finished:
            {
                brain.inRangeToAttack = false;
                brain.attacking = false;
            }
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
            phase = AttackPhase.Shooting;
        }
    }

    private void Shoot()
    {
        brain.nailShoot.ShootNail();

        shotsFired++;

        Debug.Log("Nail: Fired shot " + shotsFired + "/" + shotsToFire);

        if (shotsFired >= shotsToFire)
        {
            Debug.Log("Nail: Range attack finished");
            phase = AttackPhase.Finished;
        }
        else
        {
            cooldownTimer = shotCooldown;
            phase = AttackPhase.Cooldown;
        }
    }

    public override void Exit()
    {
        base.Exit();

        shotsFired = 0;
        shotsToFire = 0;
        cooldownTimer = 0f;

        phase = AttackPhase.Turning;
    }
}
