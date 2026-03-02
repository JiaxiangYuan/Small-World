using UnityEngine;

/// <summary>
/// PlayerOutTrigger
/// - Trigger used to reset interactables when the player leaves an area.
/// - When the player enters this trigger:
///     1. Close the associated door.
///     2. Re-enable interaction on the door.
///     3. Re-enable interaction on the recipient interactable.
/// </summary>
[RequireComponent(typeof(Collider))]
public class PlayerOutTrigger : MonoBehaviour
{
    [Header("Interactables To Reset")]
    [Tooltip("Door that should close and become interactable again.")]
    [SerializeField] private DoorInteractable doorInteractable;

    [Tooltip("Recipient interactable that should be re-enabled.")]
    [SerializeField] private RecipientInteractable recipientInteractable;

    [Header("Player Detection")]
    [Tooltip("Tag used to identify the player.")]
    [SerializeField] private string playerTag = "Player";

    private Collider triggerCollider;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider>();
    }

    /// <summary>
    /// Called when something enters the trigger.
    /// If it is the player, reset door and recipient interaction states.
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        // Close the door
        if (doorInteractable != null)
        {
            doorInteractable.CloseDoor();
        }
        
        // Re-enable door interaction
        doorInteractable.EnableInteract();
        
        // Re-enable recipient interaction
        if (recipientInteractable != null)
        {
            recipientInteractable.EnableInteract();
        }
    }
}