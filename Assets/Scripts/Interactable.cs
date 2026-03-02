using UnityEngine;

/// <summary>
/// Base class for all interactable objects.
/// Requires a Trigger Collider to define interaction range.
/// Inherit this class to implement custom interaction behavior.
/// </summary>
[RequireComponent(typeof(Collider))]
public abstract class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private string interactionText = "Interact";

    protected Collider triggerCollider;

    /// <summary>
    /// Text shown to the player UI when aiming at this object.
    /// </summary>
    public string InteractionText => interactionText;

    protected virtual void Awake()
    {
        triggerCollider = GetComponent<Collider>();
    }

    /// <summary>
    /// Called when the player interacts with this object.
    /// Must be implemented by subclasses.
    /// </summary>
    /// <param name="interactor">The player who initiated the interaction</param>
    public abstract void Interact(PlayerRayInteractor interactor);
    
    public virtual bool CanInteract()
    {
        return true;
    }
}