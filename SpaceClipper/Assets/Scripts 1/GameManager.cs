using TMPro;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
[SerializeField] private TextMeshProUGUI scoreText;
[SerializeField] private TextMeshProUGUI livesText;
[SerializeField] private int startLives = 3;
[SerializeField] private GameObject gameOverPanel;
[SerializeField] private AudioSource audioSource;
[SerializeField] private AudioClip hitSound;

private int lives;
private int score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
        scoreText.text = "Score: " + score;
        lives = startLives;
        livesText.text = "levens: " + lives;
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void AddScore(int amount)
    {
        score = score + amount;
        scoreText.text = "Score: " + score;
        audioSource.PlayOneShot(hitSound);
    }

    public void LoseLife()
    {
        lives = lives - 1;
        livesText.text = "Lives: " + lives;
        if(lives <= 0)
        {
            livesText.text = "Lives: 0";
            GameOver();
        }
    }

    private void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    // Update is called once per frame
    void Update()
    {
        
    }

}
