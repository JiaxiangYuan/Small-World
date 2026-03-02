using UnityEngine;

/// <summary>
/// Door interactable that opens after being knocked a certain number of times.
/// Each interaction plays a knock sound.
/// When the knock count reaches the required minimum, the door opens.
/// Interaction can also be enabled/disabled externally.
/// </summary>
public class DoorInteractable : Interactable
{
    [Header("Door Components")]
    [SerializeField] private Animator animator;

    [SerializeField] private AudioSource audioSource;

    [Header("Knock Settings")]
    [SerializeField] private int minimumKnocks = 3;

    [Header("Interaction State")]
    [Tooltip("Controls whether the door can currently be interacted with.")]
    [SerializeField] private bool canInteract = true;

    private int currentKnocks = 0;
    private bool isOpen = false;

    private static readonly int IsOpenHash = Animator.StringToHash("IsOpen");

    /// <summary>
    /// Called when the player interacts with the door (knocking).
    /// </summary>
    public override void Interact(PlayerRayInteractor interactor)
    {
        if (!CanInteract())
            return;

        currentKnocks++;

        if (audioSource != null)
            audioSource.Play();

        if (currentKnocks >= minimumKnocks)
        {
            OpenDoor();
        }
    }

    /// <summary>
    /// Opens the door via the animator.
    /// </summary>
    public void OpenDoor()
    {
        isOpen = true;

        if (animator != null)
            animator.SetBool(IsOpenHash, true);
    }

    /// <summary>
    /// Closes the door and resets knock progress.
    /// </summary>
    public void CloseDoor()
    {
        isOpen = false;
        currentKnocks = 0;

        if (animator != null)
            animator.SetBool(IsOpenHash, false);
    }

    /// <summary>
    /// Allows this door to be interacted with again.
    /// </summary>
    public void EnableInteract()
    {
        canInteract = true;
    }

    /// <summary>
    /// Prevents interaction with this door.
    /// </summary>
    public void DisableInteract()
    {
        canInteract = false;
    }

    /// <summary>
    /// Determines if the player can interact with the door.
    /// </summary>
    public override bool CanInteract()
    {
        return !isOpen && canInteract;
    }
}