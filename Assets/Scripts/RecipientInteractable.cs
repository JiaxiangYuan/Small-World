using UnityEngine;

/// <summary>
/// RecipientInteractable
/// - Represents a delivery recipient for a specific room.
/// - When the player interacts, it submits the delivery attempt to DeliveryManager.
/// - After interaction, it becomes non-interactable until PlayerOutTrigger re-enables it.
/// </summary>
[RequireComponent(typeof(Collider))]
public class RecipientInteractable : Interactable
{
    [Header("Recipient Settings")]
    [Tooltip("The room number this recipient corresponds to.")]
    [SerializeField] private int roomNumber;

    [Header("Dependencies")]
    [Tooltip("DeliveryManager responsible for validating deliveries.")]
    [SerializeField] private DeliveryManager deliveryManager;

    [Tooltip("A trigger object that will re-enable CanInteract when the player leaves/enters (managed elsewhere).")]
    [SerializeField] private GameObject playerOutTrigger;

    [Header("State")]
    [Tooltip("If false, this recipient cannot be interacted with.")]
    [SerializeField] private bool canInteract = true;

    public override bool CanInteract()
    {
        return canInteract;
    }

    /// <summary>
    /// Called to enable interaction.
    /// </summary>
    public void EnableInteract()
    {
        canInteract = true;
    }

    /// <summary>
    /// Called to disable interaction.
    /// </summary>
    public void DisableInteract()
    {
        canInteract = false;
    }

    public override void Interact(PlayerRayInteractor interactor)
    {
        if (!canInteract) return;

        // Submit delivery attempt for this recipient's room.
        deliveryManager.ReceiveDelivery(roomNumber);

        // Disable interaction until playerOutTrigger re-enables it.
        canInteract = false;

        // Optional: if you want to visually/physically enable a trigger object after interaction.
        if (playerOutTrigger != null)
        {
            playerOutTrigger.SetActive(true);
        }
    }
}