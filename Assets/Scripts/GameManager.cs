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

    private bool cylinderUnlocked = false;

    private bool quadUnlocked = false;

    private float mapRange = 4f;
    private float lastMapUpgradeTime = 120f;

    public int Score
    {
        get { return m_Score; }
    }

    private void Start()
    {
        gameOverPanel.SetActive(false);

        shapes = FindObjectsByType<Shape>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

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

        float moveInterval = Mathf.Max(1f, 3f - (elapsedGameTime / 15f));

        if (elapsedGameTime >= 30f && !cylinderUnlocked)
        {
            foreach (Shape shape in shapes)
            {
                if (shape.GetShapeName() == "Cylinder")
                {
                    shape.gameObject.SetActive(true);
                    cylinderUnlocked = true;

                    messageText.text = "New Shape Unlocked: Cylinder!";
                    ChooseTarget();
                    break;
                }
            }
        }

        // Unlock Quad after 60 seconds
        if (elapsedGameTime >= 60f && !quadUnlocked)
        {
            foreach (Shape shape in shapes)
            {
                if (shape.GetShapeName() == "Quad")
                {
                    shape.gameObject.SetActive(true);
                    quadUnlocked = true;

                    messageText.text = "New Shape Unlocked: Quad!";
                    ChooseTarget();
                    break;
                }
            }
        }

        // Expand map every 30 seconds after 120 seconds
        if (elapsedGameTime >= lastMapUpgradeTime)
        {
            mapRange += 2f;
            lastMapUpgradeTime += 30f;

            messageText.text = "Map Expanded! Difficulty Increased!";
        }

        moveTimer += Time.deltaTime;

        if (moveInterval > 2f)
        {
            speedText.text = "Speed: Slow";
        }
        else if (moveInterval > 1f)
        {
            speedText.text = "Speed: Medium";
        }
        else if (moveInterval > 0.5f)
        {
            speedText.text = "Speed: Fast";
        }
        else
        {
            speedText.text = "Speed: Extreme!";
        }

        if (moveTimer >= moveInterval)
        {
            moveTimer = 0f;

            foreach (Shape shape in shapes)
            {
                if (shape.gameObject.activeInHierarchy)
                {
                    shape.MoveToRandomPosition(mapRange);
                }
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
        if (quadUnlocked)
        {
            string[] availableShapes = { "Cube", "Sphere", "Capsule", "Cylinder", "Quad" };
            m_TargetShape = availableShapes[Random.Range(0, availableShapes.Length)];
        }
        else if (cylinderUnlocked)
        {
            string[] availableShapes = { "Cube", "Sphere", "Capsule", "Cylinder" };
            m_TargetShape = availableShapes[Random.Range(0, availableShapes.Length)];
        }
        else
        {
            string[] availableShapes = { "Cube", "Sphere", "Capsule" };
            m_TargetShape = availableShapes[Random.Range(0, availableShapes.Length)];
        }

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
