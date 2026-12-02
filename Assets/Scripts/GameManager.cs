using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

// ENCAPSULATION
public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text targetText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text livesText;

    private int lives = 3;

    private float timeRemaining = 5f;
    private bool isGameOver = false;

    private Shape[] shapes;

    private float moveTimer = 0f;
    private float elapsedGameTime = 0f;

    private int m_Score = 0;
    private string m_TargetShape;

    public int Score
    {
        get { return m_Score; }
    }

    private void Start()
    {
        gameOverPanel.SetActive(false);

        shapes = FindObjectsByType<Shape>(FindObjectsSortMode.None);

        UpdateLives();
        UpdateScore();
        ChooseTarget();
    }

    private void Update()
    {
        if (isGameOver)
        {
            return;
        }

        elapsedGameTime += Time.deltaTime;
        moveTimer += Time.deltaTime;

        float moveInterval = Mathf.Max(
            1f,
            3f - (elapsedGameTime / 15f)
        );

        if (moveInterval > 2f)
        {
            speedText.text = "Speed: Slow";
        }
        else if (moveInterval > 1f)
        {
            speedText.text = "Speed: Medium";
        }
        else
        {
            speedText.text = "Speed: Fast";
        }

        if (moveTimer >= moveInterval)
        {
            moveTimer = 0f;

            foreach (Shape shape in shapes)
            {
                shape.MoveToRandomPosition();
            }
        }

        timeRemaining -= Time.deltaTime;

        timerText.text = "Time: " + Mathf.Ceil(timeRemaining);

        if (timeRemaining <= 0)
        {
            ApplyPenalty("Time's Up! -5 Points");
        }
    }

    public void CheckShape(Shape selectedShape)
    {
        if (isGameOver)
        {
            return;
        }

        if (selectedShape.GetShapeName() == m_TargetShape)
        {
            AddScore(selectedShape.GetPoints());
            messageText.text = "Correct!";
        }
        else
        {
            ApplyPenalty("Wrong Shape! -5 Points");
            return;
        }

        ResetRound();
    }

    private void AddScore(int points)
    {
        if (points > 0)
        {
            m_Score += points;
            UpdateScore();
        }
    }

    private void ApplyPenalty(string reason)
    {
        m_Score -= 5;
        UpdateScore();

        LoseLife();

        if (isGameOver)
        {
            return;
        }

        if (m_Score < 0)
        {
            GameOver();
            return;
        }

        messageText.text = reason;
        ResetRound();
    }

    private void ResetRound()
    {
        timeRemaining = 5f;
        ChooseTarget();
    }

    private void UpdateScore()
    {
        scoreText.text = "Score: " + m_Score;
    }

    private void UpdateLives()
    {
        livesText.text = "Lives: " + lives;
    }

    private void LoseLife()
    {
        lives--;

        UpdateLives();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    private void ChooseTarget()
    {
        string[] shapes = { "Cube", "Sphere", "Capsule" };

        m_TargetShape = shapes[Random.Range(0, shapes.Length)];

        targetText.text = "Target: " + m_TargetShape;
    }

    private void GameOver()
    {
        isGameOver = true;

        messageText.text = "GAME OVER!";
        timerText.text = "Time: 0";

        finalScoreText.text = "Final Score: " + m_Score;

        foreach (Shape shape in shapes)
        {
            Collider shapeCollider = shape.GetComponent<Collider>();

            if (shapeCollider != null)
            {
                shapeCollider.enabled = false;
            }
        }

        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("TitleScene");
    }
}
