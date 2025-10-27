using System;
using Data.Types;
using UnityEngine;

public enum PlayerMode
{
    Human,
    Flat,
}

public interface IPlayerMove
{
    void MapMoveActions(InputManager inputManager);
    void UnMapMoveActions(InputManager inputManager);
}

[Serializable]
public class PlayerMove3D : MonoBehaviour, IPlayerMove 
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private Rigidbody rigidbody;
    [SerializeField] private float sensitivity;
    [SerializeField] private float clampX = 90f;
    public void MapMoveActions(InputManager inputManager)
    {
        Debug.Log("3D Mode");
        inputManager.MoveEvent += Move;
        inputManager.LookEvent += Look;
    }
    public void UnMapMoveActions(InputManager inputManager)
    {
        inputManager.MoveEvent -= Move;
        inputManager.LookEvent -= Look;
    }

    public void Move(Vector2 direction)
    {
        var move = new Vector3(direction.x*moveSpeed, 0, direction.y*moveSpeed);
    }

    public void Look(Vector2 direction)
    {
        var xRotation = direction.y * sensitivity;
        xRotation = Mathf.Clamp(xRotation, -clampX, clampX);
        var yRotation = direction.x * sensitivity;
        transform.Rotate(0, yRotation, 0);
        Camera.main.transform.Rotate(xRotation, 0, 0);
    }
}