using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LifeManager : MonoBehaviour
{
    public Image[] hearts;
    public GameObject gameOverPanel;

    private int lives;

    private void Start()
    {
        lives = hearts.Length;
        gameOverPanel.SetActive(false);
    }
    public void LoseLife()
    {
        lives--;
        hearts[lives].enabled = false;

        if (lives <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Debug.Log("Game Over!");
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
        public void GoBack()
    {
        SceneManager.LoadScene("Menu");
    }
}