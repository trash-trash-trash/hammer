
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public PlayerInputs playerInputs;
    public Rigidbody rb;

    [SerializeField] private PlayerStamina playerStamina;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float chargingHealSpeed = 1f;
    [SerializeField] private float rotationSpeed = 10f;

    public Transform playerTransform;

    public bool canMove = true;

    [SerializeField] private float sprintMultiplier = 2f;

    public bool isSprinting = false;
    public bool isChargingHeal = false;

    public bool canRotate = true;

    void Awake()
    {
        playerInputs.AnnounceShift += ToggleSprinting;
    }

    public void FlipCanMove(bool input)
    {
        canMove = input;
    }

    public void FlipCanRotate(bool input)
    {
        canRotate = input;
    }

    public void ToggleSprinting(bool input)
    {
        isSprinting = input && playerStamina.CanSprint;

        playerStamina.SetSprinting(isSprinting);
    }

    public void FlipIsChargingHeal(bool input)
    {
        isChargingHeal = input;
    }

    private void FixedUpdate()
    {
        if (!canMove)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        Vector2 moveInput = playerInputs.moveInput;

        Vector3 moveDirection = new Vector3(
            moveInput.x, 0f, moveInput.y
        );

        float currentSpeed = isChargingHeal
            ? chargingHealSpeed
            : moveSpeed;

        if (isSprinting && !isChargingHeal)
            currentSpeed *= sprintMultiplier;

        rb.linearVelocity = moveDirection * currentSpeed;

        if (moveDirection.sqrMagnitude > 0.01f && canRotate)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            playerTransform.rotation = Quaternion.Slerp(
                playerTransform.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );
        }
    }

    private void OnDestroy()
    {
        playerInputs.AnnounceShift -= ToggleSprinting;
    }
}
