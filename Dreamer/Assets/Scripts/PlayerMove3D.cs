using System;
using Data.Types;
using UnityEngine;

public enum PlayerMode
{
    Default,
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
    [SerializeField] private PlayerBrain brain;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float sensitivity;
    [SerializeField] private float clampX = 90f;
    private bool _active = false;
    [SerializeField] private LayerMask interactableMask;
    [SerializeField] private float interactOffset;
    [SerializeField] private float interactRadius;
    [SerializeField] private float maxSpeed = 5f;
    private Collider _currentInteractCollider;
    private bool _puzzleMode = false;
    public bool defaultMode;
    
    private Rigidbody _rigidbody;
    private Vector3 _move = Vector3.zero;

    [SerializeField] private Camera cam;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        if (brain != null)
        {
            brain.onEnableHumanMode.AddListener(MapMoveActions);
            brain.onDisableHumanMode.AddListener(UnMapMoveActions);
            if (defaultMode) brain.SetPlayerMode(PlayerMode.Human);
        }
    }

    private void OnDisable()
    {
        if (brain != null)
        {
            brain.onEnableHumanMode.RemoveListener(MapMoveActions);
            brain.onEnableFlatMode.RemoveListener(UnMapMoveActions);
        }
    }

    public void MapMoveActions(InputManager inputManager)
    {
        Debug.Log("3D Mode");
        cam.enabled = true;
        inputManager.MoveEvent += Move;
        inputManager.LookEvent += Look;
        inputManager.InteractEvent += Interact;
        
        _active = true;
    }
    public void UnMapMoveActions(InputManager inputManager)
    {
        cam.enabled = false;
        inputManager.MoveEvent -= Move;
        inputManager.LookEvent -= Look;
        inputManager.InteractEvent -= Interact;
        
        _active = false;
    }

    public void Move(Vector2 direction)
    {
        _move = new Vector3(direction.x*moveSpeed*10, 0, direction.y*moveSpeed*10);
    }

    public void Look(Vector2 direction)
    {
        var xRotation = direction.y * sensitivity;
        xRotation = Mathf.Clamp(xRotation, -clampX, clampX);
        var yRotation = direction.x * sensitivity;
        transform.Rotate(0, yRotation, 0);
        cam.transform.Rotate(-xRotation, 0, 0);
    }

    public void Interact()
    {
        if (_currentInteractCollider != null)
        {
            _currentInteractCollider.GetComponent<Interactable>().onInteract?.Invoke();
        }
    }
        

    private void Update()
    {
        Collider[] interactables = new Collider[3];
        var numInteractables = Physics.OverlapSphereNonAlloc(transform.position + transform.forward * interactOffset, interactRadius, interactables, interactableMask); 
        if (numInteractables > 0)
        {
            _currentInteractCollider = interactables[0];
        }
        else
        {
            _currentInteractCollider = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.forward * interactOffset, interactRadius);
    }

    private void FixedUpdate()
    {
        _rigidbody.AddRelativeForce(_move, ForceMode.Force);
        var flatVelocity = _rigidbody.linearVelocity;
        flatVelocity.y = 0;
        if (flatVelocity.magnitude > maxSpeed)
        {
            var velocity = flatVelocity.normalized * maxSpeed;
            _rigidbody.linearVelocity = new Vector3(velocity.x, _rigidbody.linearVelocity.y, velocity.z);
        }
    }

    public void TogglePuzzleMode()
    {
        _puzzleMode = !_puzzleMode;
        cam.enabled = !_puzzleMode;
        if (_puzzleMode)
        {
            
            brain.DisablePlayerMode();
        }

        if (!_puzzleMode)
        {
            brain.EnablePlayerMode();
        }
    }

    private void Start()
    {
    }
}