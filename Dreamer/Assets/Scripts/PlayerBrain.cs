using UnityEngine;
using UnityEngine.Events;

public class PlayerBrain : ScriptableObject 
{
    [SerializeField] private InputManager inputManager;
    public PlayerMode mode = PlayerMode.Flat;

    public UnityEvent EnableFlatMode;
    public UnityEvent DisableFlatMode;
    
    public UnityEvent EnableHumanMode;
    public UnityEvent DisableHumanMode;

    public void TogglePlayerMode()
    {
        if (mode == PlayerMode.Flat)
        {
            DisableFlatMode?.Invoke();
            mode = PlayerMode.Human;
            EnableHumanMode?.Invoke();
        }
        else if (mode == PlayerMode.Human) 
        {
            DisableHumanMode?.Invoke();
            mode = PlayerMode.Flat;
            EnableFlatMode?.Invoke();
        }
    }

    public void SetPlayerMode(PlayerMode newMode)
    {
        if (newMode != mode)
        {
            TogglePlayerMode();
        }
    }
}