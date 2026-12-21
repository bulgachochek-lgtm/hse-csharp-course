using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TMP_Text scoreText;
    public GameObject startPanel;
    public GameObject gameOverPanel;

    int score;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 0f;   // пауза, пока не нажали «Старт»
        gameOverPanel.SetActive(false);   // добавить
        startPanel.SetActive(true);       // добавить
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Счёт: " + score;
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}