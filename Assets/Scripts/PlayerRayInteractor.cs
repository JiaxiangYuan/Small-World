using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// Handles player interaction using a forward ray.
/// Displays interaction UI using TextMeshPro.
/// </summary>
public class PlayerRayInteractor : MonoBehaviour
{
    [Header("Ray Settings")]
    [SerializeField] private Transform rayOrigin; 
    [SerializeField] private float maxDistance = 3f;
    [SerializeField] private LayerMask interactLayer;

    [Header("UI")]
    [SerializeField] private TMP_Text interactionTextUI;

    [Header("Input")]
    [SerializeField] private InputActionReference interactAction;

    private Interactable currentTarget;

    private void OnEnable()
    {
        interactAction.action.Enable();
        interactAction.action.performed += OnInteract;
    }

    private void OnDisable()
    {
        interactAction.action.performed -= OnInteract;
        interactAction.action.Disable();
    }

    private void Start()
    {
        HideUI();
    }

    private void Update()
    {
        DetectInteractable();
        UpdateUI();
    }

    /// <summary>
    /// Casts a ray forward to find an interactable object
    /// </summary>
    private void DetectInteractable()
    {
        currentTarget = null;

        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactLayer))
        {
            Interactable interactable = hit.collider.GetComponentInParent<Interactable>();

            if (interactable != null && interactable.CanInteract())
            {
                currentTarget = interactable;
            }
        }
    }

    /// <summary>
    /// Updates the interaction UI text
    /// </summary>
    private void UpdateUI()
    {
        if (currentTarget != null)
        {
            interactionTextUI.text = currentTarget.InteractionText;
            interactionTextUI.enabled = true;
        }
        else
        {
            HideUI();
        }
    }

    private void HideUI()
    {
        interactionTextUI.text = "";
        interactionTextUI.enabled = false;
    }

    /// <summary>
    /// Called when the interact input is pressed
    /// </summary>
    private void OnInteract(InputAction.CallbackContext ctx)
    {
        if (currentTarget != null)
        {
            currentTarget.Interact(this);
        }
    }

    /// <summary>
    /// Debug ray visualization
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (rayOrigin == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(rayOrigin.position, rayOrigin.forward * maxDistance);
    }
}