using System;
using UnityEngine;

[Serializable]
public class PlayerMove2D : MonoBehaviour, IPlayerMove
{
    [SerializeField] private PlayerBrain brain;
    [SerializeField] private float moveSpeed;
    private Rigidbody2D _rigidbody;
    private Vector2 _move = Vector2.zero;
    [SerializeField] private float maxSpeed = 5;
    public bool defaultMode = false;
    public Camera cam;
    
    private void OnEnable()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        if (brain != null)
        {
            brain.onEnableFlatMode.AddListener(MapMoveActions);
            brain.onDisableFlatMode.AddListener(UnMapMoveActions);
            if (defaultMode) brain.SetPlayerMode(PlayerMode.Flat);
        }
    }

    private void OnDisable()
    {
        if (brain != null)
        {
            brain.onEnableFlatMode.RemoveListener(MapMoveActions);
            brain.onEnableHumanMode.RemoveListener(UnMapMoveActions);
        }
    }
    
    public void MapMoveActions(InputManager inputManager)
    {
        inputManager.MoveEvent += Move;
        cam.enabled = true;
        Debug.Log("2D Mode");
    }
    
    public void UnMapMoveActions(InputManager inputManager)
    {
        inputManager.MoveEvent -= Move;
        cam.enabled = false;
    }

    public void Move(Vector2 direction)
    {
        _move = new  Vector2(direction.x*moveSpeed*10, 0);
    }
    private void FixedUpdate()
    {
        _rigidbody.AddRelativeForce(_move, ForceMode2D.Force);
        var flatVelocity = _rigidbody.linearVelocity;
        flatVelocity.y = 0;
        if (flatVelocity.magnitude > maxSpeed)
        {
            var velocity = flatVelocity.normalized * maxSpeed;
            _rigidbody.linearVelocity = new Vector3(velocity.x, _rigidbody.linearVelocity.y);
        }
    }
    
}