using UnityEngine;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        int finalScore = PlayerPrefs.GetInt("LastScore", 0);  // optional if you want last score
        int highScore = PlayerPrefs.GetInt("Highscore", 0);

        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + finalScore;

        if (highScoreText != null)
            highScoreText.text = "Highscore: " + highScore;
    }
}
