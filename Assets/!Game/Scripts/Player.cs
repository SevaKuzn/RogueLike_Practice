using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Player : MonoBehaviour
{
    [SerializeField] public float _maxHealth = 100f;
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float jumpCooldown = 0.3f;

    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference interactAction;

    [SerializeField] private Rigidbody _rigidBody;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private LayerMask groundMask;

    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private Camera playerCamera;

    [SerializeField] private int _maxArrows = 50;

    [SerializeField] private float _respawnDelay = 2f;
    [SerializeField] private TextMeshProUGUI _healthText;

    public Health _health;
    public int Arrows { get; private set; } = 0;
    private float _pitch;
    private bool _isGrounded;
    private bool _jumpRequested;
    private float _lastJumpTime;
    private bool _isDead = false;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _health = new Health(0, _maxHealth);

        _rigidBody.interpolation = RigidbodyInterpolation.Interpolate;
        _rigidBody.constraints = RigidbodyConstraints.FreezeRotation;
        _rigidBody.linearDamping = 0f;
        _rigidBody.angularDamping = 0f;
        _rigidBody.useGravity = true;
        _rigidBody.collisionDetectionMode = CollisionDetectionMode.Continuous;

        playerCamera = Camera.main;

        if (_healthText == null)
        {
            GameObject healthObj = GameObject.Find("HealthText");
            _healthText = healthObj.GetComponent<TextMeshProUGUI>();
        }
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        lookAction.action.Enable();
        jumpAction.action.Enable();
        interactAction.action.Enable();

        jumpAction.action.performed += OnJump;
        interactAction.action.performed += OnInteract;
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();
        interactAction.action.Disable();

        jumpAction.action.performed -= OnJump;
        interactAction.action.performed -= OnInteract;
    }

    private void Update()
    {
        _healthText.text = $"Health: {_health.CurrentHealth}";
        CheckDeath();

        if (_isDead) return;

        HandleLook();
        CheckGround();
    }

    private void FixedUpdate()
    {
        if (_isDead) return;

        HandleMove();
    }
    private void CheckDeath()
    {
        if (_isDead) return;
    }

    private void Die()
    {
        _isDead = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        _rigidBody.isKinematic = true;
        GetComponent<Collider>().enabled = false;

        Invoke(nameof(RestartGame), _respawnDelay);
    }

    private void RestartGame()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    private void CheckGround()
    {
        Vector3 checkPos = groundCheck != null ? groundCheck.position : transform.position;

        Color gizmoColor = _isGrounded ? Color.green : Color.red;
        Debug.DrawRay(checkPos, Vector3.down * 0.1f, gizmoColor);

        _isGrounded = Physics.CheckSphere(checkPos, groundCheckRadius, groundMask, QueryTriggerInteraction.Ignore);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (_isDead) return;

        if (Time.time - _lastJumpTime < jumpCooldown)
        {
            return;
        }

        _jumpRequested = true;
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (_isDead) return;

        TryInteract();
    }

    private void TryInteract()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableLayer))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null && interactable.CanInteract)
            {
                interactable.Interact(this);
            }
        }
    }

    private void HandleLook()
    {
        Vector2 lookInput = lookAction != null ? lookAction.action.ReadValue<Vector2>() : Vector2.zero;

        transform.Rotate(Vector3.up * lookInput.x * mouseSensitivity);

        _pitch = Mathf.Clamp(_pitch - lookInput.y * mouseSensitivity, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }

    private void HandleMove()
    {
        Vector2 moveInput = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
        Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;

        Vector3 velocity = _rigidBody.linearVelocity;
        Vector3 horizontalVel = new Vector3(moveDir.x * moveSpeed, velocity.y, moveDir.z * moveSpeed);

        _rigidBody.linearVelocity = horizontalVel;

        if (_jumpRequested && _isGrounded)
        {
            if (Mathf.Abs(velocity.y) < 1f)
            {
                _jumpRequested = false;
                _rigidBody.AddForce(Vector3.up * jumpForce * _rigidBody.mass, ForceMode.Impulse);
                _lastJumpTime = Time.time;
            }
            else
            {
                _jumpRequested = false;
            }
        }
        if (!_isGrounded)
        {
            _jumpRequested = false;
        }
    }
    public void AddHealth(float amount)
    {
        if (_isDead) return;
        
        _health.HealHealth(amount);
        Debug.Log($"Игрок получил +{amount}");
    }

    public void AddArrows(int amount)
    {
        if (_isDead) return;

        Arrows = Mathf.Min(Arrows + amount, _maxArrows);
        Debug.Log($"Игрок получил +{amount} стрел. Всего стрел: {Arrows}/{_maxArrows}");
    }

    public bool UseArrow()
    {
        if (_isDead) return false;

        if (Arrows > 0)
        {
            Arrows--;
            return true;
        }
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));
        Gizmos.DrawRay(ray.origin, ray.direction * interactDistance);
    }
}