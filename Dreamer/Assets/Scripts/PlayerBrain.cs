using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "PlayerBrain", menuName = "ScriptableObjects/PlayerBrain", order = 1)]
public class PlayerBrain : ScriptableObject 
{
    [SerializeField] private InputManager inputManager;
    public PlayerMode mode = PlayerMode.Default;

    public UnityEvent<InputManager> onEnableFlatMode;
    public UnityEvent<InputManager> onDisableFlatMode;
    
    public UnityEvent<InputManager> onEnableHumanMode;
    public UnityEvent<InputManager> onDisableHumanMode;


    private void OnEnable()
    {
        mode = PlayerMode.Default;
        inputManager.SwitchEvent += Switch;
    }

    public void TogglePlayerMode()
    {
        if (mode == PlayerMode.Flat)
        {
            onDisableFlatMode?.Invoke(inputManager);
            mode = PlayerMode.Human;
            onEnableHumanMode?.Invoke(inputManager);
            Cursor.lockState = CursorLockMode.Locked;
        }
        else if (mode == PlayerMode.Human) 
        {
            onDisableHumanMode?.Invoke(inputManager);
            mode = PlayerMode.Flat;
            onEnableFlatMode?.Invoke(inputManager);
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void DisablePlayerMode()
    {
        if (mode == PlayerMode.Flat)
        {
            onDisableFlatMode?.Invoke(inputManager);
        }

        if (mode == PlayerMode.Human)
        {
            onDisableHumanMode?.Invoke(inputManager);
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void EnablePlayerMode()
    {
        SetPlayerMode(mode);
    }

    public void SetPlayerMode(PlayerMode newMode)
    {
        DisablePlayerMode();
        if (newMode == PlayerMode.Human)
        {
            mode = PlayerMode.Human;
            onEnableHumanMode?.Invoke(inputManager);
            Cursor.lockState = CursorLockMode.Locked;
        }
        else if (newMode == PlayerMode.Flat)
        {
            mode = PlayerMode.Flat;
            onEnableFlatMode?.Invoke(inputManager);
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void Switch()
    {
        if (mode == PlayerMode.Flat)
        {
            SetPlayerMode(PlayerMode.Human);
        }

        if (mode == PlayerMode.Human)
        {
            SetPlayerMode(PlayerMode.Flat);
        }
    }
}