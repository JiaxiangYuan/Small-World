using UnityEngine;
using TMPro;

/// <summary>
/// Global score manager.
/// Holds the current score and updates the UI.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    /// <summary>
    /// Static reference to the current ScoreManager instance.
    /// </summary>
    private static ScoreManager instance;
    
    private static int currentScore = 0;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // Initialize UI with starting score
        UpdateScoreUI();
    }

    /// <summary>
    /// Adds points to the current score.
    /// Can be called from anywhere.
    /// </summary>
    /// <param name="amount">Amount of score to add</param>
    public static void AddScore(int amount)
    {
        currentScore += amount;

        if (instance != null)
        {
            instance.UpdateScoreUI();
        }
    }

    /// <summary>
    /// Resets the score to zero.
    /// </summary>
    public static void ResetScore()
    {
        currentScore = 0;

        if (instance != null)
        {
            instance.UpdateScoreUI();
        }
    }

    /// <summary>
    /// Updates the TMP text with the current score value.
    /// </summary>
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
    }
}