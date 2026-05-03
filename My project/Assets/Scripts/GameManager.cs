using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text finalScoreText;
    [SerializeField] private Image[] lifeImages;

    [Header("Bad Bubble")]
    [SerializeField] private bool badBubbleEndsGame = true;
    [SerializeField] private int badBubblePenalty = 5;

    [Header("Lives")]
    [SerializeField] private int maxLives = 5;
    [SerializeField] private float lifeTickSeconds = 2f;

    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }

    private int lives;
    private float lifeTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        lives = maxLives;
        lifeTimer = lifeTickSeconds;
        UpdateLivesUI();
        UpdateScoreUI();
    }

    private void Update()
    {
        if (IsGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Restart();
            }
            return;
        }

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            lifeTimer = lifeTickSeconds;
            LoseLife();
        }
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;

        Score += amount;
        if (Score < 0) Score = 0;
        UpdateScoreUI();

        if (amount > 0)
        {
            RefillLives();
        }
    }

    public void OnBadBubble()
    {
        if (IsGameOver) return;

        if (badBubbleEndsGame)
        {
            GameOver();
        }
        else
        {
            AddScore(-badBubblePenalty);
        }
    }

    public void GameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        if (finalScoreText != null)
        {
            finalScoreText.text = "Final Score: " + Score;
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + Score;
        }
    }

    private void LoseLife()
    {
        if (IsGameOver) return;

        lives--;
        if (lives < 0) lives = 0;
        UpdateLivesUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    private void UpdateLivesUI()
    {
        if (lifeImages == null || lifeImages.Length == 0) return;

        for (int i = 0; i < lifeImages.Length; i++)
        {
            if (lifeImages[i] != null)
            {
                lifeImages[i].enabled = i < lives;
            }
        }
    }

    private void RefillLives()
    {
        lives = maxLives;
        lifeTimer = lifeTickSeconds;
        UpdateLivesUI();
    }
}
