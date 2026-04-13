using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DropController : MonoBehaviour
{
    private Rigidbody2D rb;

    private bool isStopped = false;
    private bool isInZone = false;

    private static int score = 0;
    private static int misses = 0;

    public Transform zoneCenter;
    public Transform spawnPoint;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI gameOverText;

    private float baseGravity = 2f;
    private float gameTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        ResetBlock();

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
            gameOverText.text = "GAME OVER\nPress R to restart";
        }

        if (resultText != null)
            resultText.text = "";

        UpdateUI();
    }

    void Update()
    {
        gameTimer += Time.deltaTime;

        UpdateDifficulty();

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isStopped)
        {
            StopObject();
        }
    }

    void UpdateDifficulty()
    {
        float multiplier = 1f + Mathf.Min(gameTimer / 60f, 1f);
        rb.gravityScale = baseGravity * multiplier;
    }

    void StopObject()
    {
        if (isStopped) return;

        isStopped = true;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;

        if (isInZone && zoneCenter != null)
        {
            float distY = Mathf.Abs(transform.position.y - zoneCenter.position.y);

            if (distY < 0.2f)
            {
                score += 2;
                ShowResult("PERFECT", Color.green);
            }
            else if (distY < 0.6f)
            {
                score += 1;
                ShowResult("GOOD", Color.yellow);
            }
            else
            {
                score = Mathf.Max(0, score - 1); 
                ShowResult("BAD", Color.red);
            }
        }
        else
        {
            misses++;
            ShowResult("MISS", Color.purple);
        }

        UpdateUI();

        if (misses >= 3)
        {
            GameOver();
            return;
        }

        Invoke(nameof(NextBlock), 0.3f);
    }

    void NextBlock()
    {
        ResetBlock();
    }

    void ResetBlock()
    {
        transform.position = spawnPoint.position;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = baseGravity;

        isStopped = false;
    }

    void GameOver()
    {
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }
    }

    void RestartGame()
    {
        score = 0;
        misses = 0;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ShowResult(string text, Color color)
    {
        if (resultText != null)
        {
            resultText.text = text;
            resultText.color = color;
        }

        Invoke(nameof(ClearResult), 0.5f);
    }

    void ClearResult()
    {
        if (resultText != null)
            resultText.text = "";
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score + " | Misses: " + misses;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zone"))
            isInZone = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Zone"))
            isInZone = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.collider.CompareTag("Ground") && !isStopped)
        {
            isStopped = true;

            misses++;
            ShowResult("MISS", Color.purple);

            UpdateUI();

            if (misses >= 3)
            {
                GameOver();
                return;
            }

            Invoke(nameof(NextBlock), 0.3f);
        }
    }
}