using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player movement using WASD and mouse look using the New Input System.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Mouse Look Settings")]
    [SerializeField] private float mouseSensitivity = 2.5f;
    [SerializeField] private Transform cameraPivot;

    [Header("Vertical Look Limits")]
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 30f;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 lookInput;

    private float xRotation = 0f;

    private PlayerInputActions inputActions;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        inputActions = new PlayerInputActions();

        // Movement input callbacks
        inputActions.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += _ => moveInput = Vector2.zero;

        // Mouse look input callbacks
        inputActions.Player.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Look.canceled += _ => lookInput = Vector2.zero;
    }

    private void OnEnable()
    {
        inputActions.Enable();

        // Lock cursor for FPS-style control
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update()
    {
        HandleMovement();
        HandleMouseLook();
    }

    /// <summary>
    /// Handles WASD movement.
    /// </summary>
    private void HandleMovement()
    {
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        controller.Move(move * moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Handles mouse look.
    /// </summary>
    private void HandleMouseLook()
    {
        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;
        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

        cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        
        transform.Rotate(Vector3.up * mouseX);
    }
}