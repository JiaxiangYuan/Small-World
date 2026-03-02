using UnityEngine;

/// <summary>
/// DeliveryStationInteractable
/// - Player interacts here to receive a new delivery request (from DeliveryManager).
/// - After accepting a request, this station becomes non-interactable.
/// - It becomes interactable again only when the current request is successfully submitted.
/// </summary>
[RequireComponent(typeof(Collider))]
public class DeliveryStationInteractable : Interactable
{
    [Header("Dependencies")]
    [Tooltip("DeliveryManager responsible for creating and validating delivery requests.")]
    [SerializeField] private DeliveryManager deliveryManager;

    [Header("State")]
    [Tooltip("If true, this station can be interacted with to accept a new request.")]
    [SerializeField] private bool canInteract = true;

    /// <summary>
    /// When a delivery request is successfully completed, so the station can be used again.
    /// </summary>
    public void NotifyDeliverySubmittedSuccessfully()
    {
        canInteract = true;
    }

    public override bool CanInteract()
    {
        return canInteract;
    }

    public override void Interact(PlayerRayInteractor interactor)
    {
        if (!canInteract) return;

        // Create a new request and attach the item to the player's hand via DeliveryManager.
        deliveryManager.CreateRandomDeliveryRequest();

        // After taking a request, station cannot be interacted with until submission success.
        canInteract = false;
    }
    
    /// <summary>
    /// Allows this door to be interacted with again.
    /// </summary>
    public void EnableInteract()
    {
        canInteract = true;
    }

    /// <summary>
    /// Prevents interaction with this delivery station.
    /// </summary>
    public void DisableInteract()
    {
        canInteract = false;
    }
}