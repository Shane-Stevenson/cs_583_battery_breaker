using UnityEngine;
using UnityEngine.SceneManagement; // Needed to restart the game
using TMPro; // Needed if you want to show the score

public class GameManager : MonoBehaviour
{
    // A "Static" variable lets other scripts find this easily
    public static GameManager Instance;

    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText; // Optional: for showing score
    
    private bool _isGameOver = false;

    void Awake()
    {
        // Singleton pattern: ensures only one GameManager exists
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void EndGame()
    {
        if (_isGameOver) return;

        _isGameOver = true;
        Debug.Log("Game Over Triggered");

        // Show the Game Over UI
        gameOverPanel.SetActive(true);

        // Stop the game time (Pause everything)
        Time.timeScale = 0f; 
    }

    public void RestartGame()
    {
        // Reset time speed before reloading
        Time.timeScale = 1f;

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}