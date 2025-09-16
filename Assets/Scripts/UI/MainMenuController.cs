using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void OnPlayButtonClicked()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OnSettingsButtonClicked()
    {
        // Open settings panel
    }

    public void OnExitButtonClicked()
    {
        Application.Quit();
    }
}