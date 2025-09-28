using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Game");   // loads your game scene
    }

    public void OpenCredits()
    {
        SceneManager.LoadScene("CreditsScene");   // loads your credits scene
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
