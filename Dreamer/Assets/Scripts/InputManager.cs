using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputManager", menuName = "Scriptable Objects/InputManager")]
public class InputManager : ScriptableObject
{
    [SerializeField] private InputActionAsset inputActionAsset;

    public event UnityAction<Vector2> MoveEvent;
    public event UnityAction JumpEvent;
    public event UnityAction JumpCancelEvent;
    public event UnityAction InteractEvent;
    public event UnityAction<Vector2> LookEvent;

    public event UnityAction SwitchEvent;

    private InputAction _moveAction, _jumpAction, _interactAction, _lookAction, _switchAction;

    private void OnEnable()
    {
        Debug.Log("OnEnable");
        _moveAction = inputActionAsset.FindAction("Move");
        _jumpAction = inputActionAsset.FindAction("Jump");
        _interactAction = inputActionAsset.FindAction("Interact");
        _lookAction = inputActionAsset.FindAction("Look");
        _switchAction = inputActionAsset.FindAction("Switch");

        _moveAction.started += OnMove;
        _moveAction.performed += OnMove;
        _moveAction.canceled += OnMove;

        _jumpAction.started += OnJump;
        _jumpAction.performed += OnJump;
        _jumpAction.canceled += OnJump;

        _interactAction.started += OnInteract;
        _interactAction.performed += OnInteract;
        _interactAction.canceled += OnInteract;

        _lookAction.started += OnLook;
        _lookAction.performed += OnLook;
        _lookAction.canceled += OnLook;
        
        _switchAction.started += OnSwitch;
        _switchAction.performed += OnSwitch;
        _switchAction.canceled += OnSwitch;

        _moveAction.Enable();
        _jumpAction.Enable();
        _interactAction.Enable();
        _lookAction.Enable();
        _switchAction.Enable();
    }

    private void OnDisable()
    {
        Debug.Log("OnDisable");
        _moveAction.started -= OnMove;
        _moveAction.performed -= OnMove;
        _moveAction.canceled -= OnMove;

        _jumpAction.started -= OnJump;
        _jumpAction.performed -= OnJump;
        _jumpAction.canceled -= OnJump;

        _interactAction.started -= OnInteract;
        _interactAction.performed -= OnInteract;
        _interactAction.canceled -= OnInteract;

        _lookAction.started -= OnLook;
        _lookAction.performed -= OnLook;
        _lookAction.canceled -= OnLook;
        
        _switchAction.started -= OnSwitch;
        _switchAction.performed -= OnSwitch;
        _switchAction.canceled -= OnSwitch;
        
        _moveAction.Disable();
        _jumpAction.Disable();
        _interactAction.Disable();
        _lookAction.Disable();
        _switchAction.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        MoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (JumpEvent != null && context.started)
        {
            JumpEvent.Invoke();
        }

        if (JumpCancelEvent != null && context.canceled)
        {
            JumpCancelEvent.Invoke();
        }
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (InteractEvent != null && context.started)
        {
            InteractEvent.Invoke();
        }
    }

    private void OnLook(InputAction.CallbackContext context)
    {
        LookEvent?.Invoke(context.ReadValue<Vector2>());
    }

    private void OnSwitch(InputAction.CallbackContext context)
    {
        SwitchEvent?.Invoke();
    }
}
