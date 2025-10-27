using System;
using UnityEngine;

[Serializable]
public class PlayerMove2D : MonoBehaviour, IPlayerMove
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private Rigidbody2D rigidbody;
    public void MapMoveActions(InputManager inputManager)
    {
        inputManager.MoveEvent += Move;
        Debug.Log("2D Mode");
    }
    
    public void UnMapMoveActions(InputManager inputManager)
    {
        inputManager.MoveEvent -= Move;
    }

    public void Move(Vector2 direction)
    {
        var move = new  Vector2(direction.x*moveSpeed, rigidbody.linearVelocity.y);
    }
    
}