using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void RetryGame()
    {
        // Loads the Game scene again
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        // Exits the application
        Application.Quit();

        // This line helps in Editor (optional)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
