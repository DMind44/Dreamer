using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PuzzleTable : Interactable
{
    public UnityEvent onExitTable;
    public InputManager inputManager;

    public void EnterTable()
    {
        inputManager.InteractEvent += ExitTable;
    }

    public void ExitTable()
    {
        onExitTable.Invoke();
        inputManager.InteractEvent -= ExitTable;
    }
}