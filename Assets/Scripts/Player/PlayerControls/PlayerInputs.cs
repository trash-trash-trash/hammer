using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    private InputSystem_Actions inputActions;

    public Vector2 moveInput;

    public event Action<bool> AnnounceLeftClick;
    public event Action<bool> AnnounceRightClick;

    public event Action<bool> AnnounceE;

    public event Action<bool> AnnounceI;
    public event Action<bool> AnnounceJ;
    public event Action<bool> AnnounceK;
    public event Action<bool> AnnounceL;

    public event Action<bool> AnnounceSpace;

    public event Action<bool> AnnounceEscape;

    public event Action<bool> AnnounceShift;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();

        inputActions.Player.Attack.performed += LeftClick;
        inputActions.Player.Attack.canceled += LeftClick;

        inputActions.Player.RightClick.performed += RightClick;
        inputActions.Player.RightClick.canceled += RightClick;

        inputActions.Player.E.performed += PressE;
        inputActions.Player.E.canceled += PressE;

        inputActions.Player.I.performed += PressI;
        inputActions.Player.I.canceled += PressI;

        inputActions.Player.J.performed += PressJ;
        inputActions.Player.J.canceled += PressJ;

        inputActions.Player.K.performed += PressK;
        inputActions.Player.K.canceled += PressK;

        inputActions.Player.L.performed += PressL;
        inputActions.Player.L.canceled += PressL;

        inputActions.Player.Space.performed += PressSpace;
        inputActions.Player.Space.canceled += PressSpace;

        inputActions.Player.Escape.performed += PressEscape;
        inputActions.Player.Escape.canceled += PressEscape;

        inputActions.Player.Shift.performed += PressShift;
        inputActions.Player.Shift.canceled += PressShift;

        inputActions.Player.Enable();
    }
    

    private void Update()
    {
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();
    }


    private void PressSpace(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceSpace?.Invoke(true);
        else if (input.canceled)
            AnnounceSpace?.Invoke(false);
    }

    private void PressL(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceL?.Invoke(true);
        else if (input.canceled)
            AnnounceL?.Invoke(false);
    }

    private void PressK(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceK?.Invoke(true);
        else if (input.canceled)
            AnnounceK?.Invoke(false);
    }

    private void PressJ(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceJ?.Invoke(true);
        else if (input.canceled)
            AnnounceJ?.Invoke(false);
    }

    private void PressI(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceI?.Invoke(true);
        else if (input.canceled)
            AnnounceI?.Invoke(false);
    }

    private void PressShift(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceShift?.Invoke(true);
        else if (input.canceled)
            AnnounceShift?.Invoke(false);
    }
    private void PressEscape(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceEscape?.Invoke(true);
        else if (input.canceled)
            AnnounceEscape?.Invoke(false);
    }

    private void PressE(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceE?.Invoke(true);
        else if (input.canceled)
            AnnounceE?.Invoke(false);
    }

    private void LeftClick(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceLeftClick?.Invoke(true);
        else if (input.canceled)
            AnnounceLeftClick?.Invoke(false);
    }


    private void RightClick(InputAction.CallbackContext input)
    {
        if (input.performed)
            AnnounceRightClick?.Invoke(true);
        else if (input.canceled)
            AnnounceRightClick?.Invoke(false);
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
        inputActions.Player.Attack.performed -= LeftClick;
        inputActions.Player.Attack.canceled -= LeftClick;
        inputActions.Player.RightClick.performed -= RightClick;
        inputActions.Player.RightClick.canceled -= RightClick;
        inputActions.Player.E.performed -= PressE;
        inputActions.Player.E.canceled -= PressE;
        inputActions.Player.I.performed -= PressI;
        inputActions.Player.I.canceled -= PressI;
        inputActions.Player.J.performed -= PressJ;
        inputActions.Player.J.canceled -= PressJ;
        inputActions.Player.K.performed -= PressK;
        inputActions.Player.K.canceled -= PressK;
        inputActions.Player.L.performed -= PressL;
        inputActions.Player.L.canceled -= PressL;
        inputActions.Player.Space.performed -= PressSpace;
        inputActions.Player.Space.canceled -= PressSpace;
        inputActions.Player.Escape.performed -= PressEscape;
        inputActions.Player.Escape.canceled -= PressEscape;
    }
}