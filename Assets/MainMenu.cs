using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Loads the game scene when the "Play" button is clicked
    public void PlayGame()
    {
        // Load the next scene in the build index (e.g., Scene 1)
        SceneManager.LoadSceneAsync(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
