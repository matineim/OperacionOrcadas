using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameState gameState = GameState.Playing;
    public static GameManager instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PauseGame()
    {
        gameState = GameState.Paused;
        Time.timeScale = 0f;
    }

    public void TriggerGameOver()
    {
        gameState = GameState.GameOver;
        Time.timeScale = 0f;
        Debug.Log("Game Over!");
    }

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        gameState = GameState.Playing;
        SceneManager.LoadScene(sceneName);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        gameState = GameState.Playing;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
