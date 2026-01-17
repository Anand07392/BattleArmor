using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject LosePanel;
    [SerializeField] GameObject WinPanel;

    private int enemyCount;
    private bool gameEnded = false;

    public static GameManager instance;
    void Awake()
    {
        // Singleton
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LosePanel.SetActive(false);
        WinPanel.SetActive(false);

        enemyCount = 5;
    }

    public void ShowLosePanel()
    {
        if (gameEnded) return;

        gameEnded = true;
        LosePanel.SetActive(true);
        //Time.timeScale = 0f; // pause game
    }
    public void ShowWinPanel()
    {
        //if (gameEnded) return;

        enemyCount--;

        if (enemyCount <= 0)
        {
            gameEnded = true;
            WinPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
    public void RestartGame()
    {
        Time.timeScale = 1f; // Resume the game
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void StartGame()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1f; // Resume the game
    }
}
