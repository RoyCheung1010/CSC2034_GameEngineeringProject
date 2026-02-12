using UnityEngine;
using UnityEngine.UI;  // Required for UI components

public class UIManager : MonoBehaviour
{
    // References to the UI Text components
    [SerializeField] private Text scoreText;
    [SerializeField] private Text highScoreText;
    [SerializeField] private Text lifeCountText;
    [SerializeField] private Text levelText;

    private int currentScore = 0;
    private int bestScore = 0;
    private int lifeCount = 3;  // Example starting lives
    private int currentLevel = 1;

    // Update is called once per frame
    void Start()
    {
        UpdateUI();
    }

    // Method to update the score and best score
    public void UpdateScore(int score)
    {
        currentScore = score;
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
        }
        UpdateUI();
    }

    // Method to update the life count
    public void UpdateLifeCount(int lives)
    {
        lifeCount = lives;
        UpdateUI();
    }

    // Method to update the current level
    public void UpdateLevel(int level)
    {
        currentLevel = level;
        UpdateUI();
    }

    // Method to update the UI elements
    private void UpdateUI()
    {
        // Updating text fields with the current values
        scoreText.text = "Score: " + currentScore.ToString();
        highScoreText.text = "HighScore: " + bestScore.ToString();
        lifeCountText.text = "Lives: " + lifeCount.ToString();
        levelText.text = "Level: " + currentLevel.ToString();
    }
}
