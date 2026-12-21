using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Input_DeviceTracker : MonoBehaviour
{
    public static bool UsingGamepad { get; private set; }
    public static event Action<bool> OnDeviceChanged;


    private void HandleActionChange(object obj, InputActionChange change)
    {
        if (change != InputActionChange.ActionPerformed) return;
        if (obj is not InputAction action || action.activeControl == null) return;

        bool gamepad = action.activeControl.device is Gamepad;
        if (gamepad == UsingGamepad) return;

        UsingGamepad = gamepad;
        OnDeviceChanged?.Invoke(gamepad);
    }

    private void OnEnable()
    {
        InputSystem.onActionChange += HandleActionChange; 
    }

    private void OnDisable() 
    {
        InputSystem.onActionChange -= HandleActionChange; 
    }

}
