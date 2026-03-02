using UnityEngine;
using TMPro;

/// <summary>
/// DeliveryManager
/// - Creates random delivery requests (room + item prefab).
/// - Spawns the requested prefab as a child of PlayerHand.
/// - Validates a delivery attempt against the current request and rewards/penalizes score.
/// </summary>
public class DeliveryManager : MonoBehaviour
{
    [Header("Delivery Content")]
    [Tooltip("Possible item prefabs to deliver.")]
    [SerializeField] private GameObject[] prefabs;

    [Tooltip("Possible room numbers for deliveries.")]
    [SerializeField] private int[] roomNumbers;

    [Header("Player & UI")]
    [Tooltip("The transform where the requested item will be attached (e.g., player's hand).")]
    [SerializeField] private GameObject PlayerHand;

    [Tooltip("UI text to show the current instruction.")]
    [SerializeField] private TMP_Text Instruction;

    [Header("Audio")]
    [Tooltip("Sound played when delivery is correct.")]
    [SerializeField] private AudioClip correctSnd;

    [Tooltip("Sound played when delivery is wrong.")]
    [SerializeField] private AudioClip wrongSnd;

    [Tooltip("AudioSource on this object used for playing sounds.")]
    [SerializeField] private AudioSource audioSource;

    [Header("Interactables")]
    [SerializeField] private DeliveryStationInteractable deliveryStationInteractable;

    /// <summary>
    /// A single delivery request (room + prefab).
    /// </summary>
    private struct DeliveryRequest
    {
        public int RoomNumber;
        public GameObject Prefab;

        public DeliveryRequest(int roomNumber, GameObject prefab)
        {
            RoomNumber = roomNumber;
            Prefab = prefab;
        }
    }

    private bool hasActiveRequest = false;
    private DeliveryRequest currentRequest;

    // The spawned instance currently attached to PlayerHand (if any).
    private GameObject heldItemInstance;

    private void Start()
    {
        Random.InitState((int)System.DateTime.Now.Ticks);
    }
    
    /// <summary>
    /// Creates a new random delivery request:
    /// - Picks a random room number and a random prefab.
    /// - Spawns the prefab under PlayerHand.
    /// - Updates the instruction text.
    /// </summary>
    public void CreateRandomDeliveryRequest()
    {
        hasActiveRequest = false;

        // Randomly select request components.
        int room = roomNumbers[Random.Range(0, roomNumbers.Length)];
        GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];

        // Store current request.
        currentRequest = new DeliveryRequest(room, prefab);
        hasActiveRequest = true;

        // Spawn the item and attach it to PlayerHand.
        heldItemInstance = Instantiate(prefab, PlayerHand.transform);
        heldItemInstance.transform.localPosition = Vector3.zero;
        heldItemInstance.transform.localRotation = Quaternion.identity;
        heldItemInstance.transform.localScale = Vector3.one;

        // Update instruction text.
        if (Instruction != null)
        {
            Instruction.text = $"Deliver this to room {room}";
        }
    }

    /// <summary>
    /// Attempts to submit a delivery for the given room number:
    /// - If no request exists, treat as wrong and do nothing else.
    /// - If room mismatches, play wrong sound and subtract score.
    /// - If room matches, play correct sound and add score, then clear the request and held item.
    /// </summary>
    /// <param name="roomNumber">The room number being delivered to.</param>
    public void ReceiveDelivery(int roomNumber)
    {
        if (!hasActiveRequest)
        {
            audioSource.PlayOneShot(wrongSnd);
            ScoreManager.AddScore(-5);
            return;
        }

        bool isCorrect = (roomNumber == currentRequest.RoomNumber);

        if (!isCorrect)
        {
            audioSource.PlayOneShot(wrongSnd);
            ScoreManager.AddScore(-5);
            return;
        }
        
        audioSource.PlayOneShot(correctSnd);
        ScoreManager.AddScore(5);
        
        ClearHeldItem();
        hasActiveRequest = false;

        // Re-enable delivery station interaction
        if (deliveryStationInteractable != null)
        {
            deliveryStationInteractable.EnableInteract();
        }
        
        if (Instruction != null)
        {
            Instruction.text = $"Return to the Delivery station and pick the new package";
        }
    }

    /// <summary>
    /// Destroys the held item instance if it exists.
    /// </summary>
    private void ClearHeldItem()
    {
        if (heldItemInstance != null)
        {
            Destroy(heldItemInstance);
            heldItemInstance = null;
        }
    }
}