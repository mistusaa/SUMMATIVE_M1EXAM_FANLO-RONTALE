using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class BallController : MonoBehaviour
{
    public float initialSpeed = 5f;
    private Rigidbody rb;
    private int score = 0;
    private int lives = 3;  // start with some lives

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    // Extra settings for ball scaling and speed
    public float speedMultiplier = 1.1f;   // how much faster each block hit
    public float shrinkFactor = 0.9f;      // how much smaller each block hit
    public float minBallSize = 0.3f;       // prevent ball from disappearing

    // Respawn position
    private Vector3 respawnPosition = new Vector3(550.5f, 8f, -422.3f);

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        LaunchBall();
        UpdateUI();
    }

    void LaunchBall()
    {
        Vector3 randomDir = new Vector3(Random.Range(-1f, 1f), 0, 1).normalized;
        rb.velocity = randomDir * initialSpeed;
    }

    void RespawnBall()
{
    // respawn at your given coordinates
    transform.position = new Vector3(550.5f, 8f, -422.3f);

    rb.velocity = Vector3.zero; // stop ball
    
    // reset to your original ball size
    transform.localScale = new Vector3(13.69951f, 13.69951f, 13.69951f);

    // relaunch after 1 second delay
    Invoke(nameof(LaunchBall), 1f);

    UpdateUI();
}

    void OnCollisionEnter(Collision collision)
    {
        // ✅ Ball hits a Block
        if (collision.gameObject.CompareTag("Block"))
        {
            score += 1;
            Destroy(collision.gameObject);
            UpdateUI();

            // Speed up the ball
            rb.velocity *= speedMultiplier;

            // Shrink the ball but keep it above minimum size
            Vector3 newScale = transform.localScale * shrinkFactor;
            if (newScale.x > minBallSize && newScale.y > minBallSize && newScale.z > minBallSize)
            {
                transform.localScale = newScale;
            }
        }

        // ✅ Ball hits the Paddle
        if (collision.gameObject.CompareTag("Paddle"))
        {
            float hitPoint = (transform.position.x - collision.transform.position.x) / collision.collider.bounds.size.x;
            Vector3 direction = new Vector3(hitPoint, 0, 1).normalized;
            rb.velocity = direction * rb.velocity.magnitude;
        }
    }

    void OnTriggerEnter(Collider other)
{
    PlayerPrefs.SetInt("LastScore", score);

    if (other.CompareTag("LoseZone"))
        {
            lives--; // ⬅ decrease life

            if (lives <= 0)
            {
                // ✅ Save highscore
                int currentHighscore = PlayerPrefs.GetInt("Highscore", 0);
                if (score > currentHighscore)
                {
                    PlayerPrefs.SetInt("Highscore", score);
                }

                SceneManager.LoadScene("GameOver");
            }
            else
            {
                RespawnBall(); // ⬅ call respawn method
            }
        }
}

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }
}
