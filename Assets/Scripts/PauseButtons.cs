using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// Done by: Charlie Dobson
/// Pause menu buttons
/// </summary>
public class PauseButtons : MonoBehaviour
{
    public GameObject firstButton;

    // This is so that everytime the game object is enabled, it sets the game object to the first button. 
    private void OnEnable()
    {
        GameManager.Instance.eventSystemHandler.SetButton(firstButton);
    }

    // Resumes the game using the button
    public void Resume()
    {
        GameManager.Instance.gameStateManager.SetGameStates(GameStates.gamePlay);
    }

    // Takes you back to the main menu
    public void MainMenuButton()
    {
        SceneManager.LoadScene("MainMenuScene");
        GameManager.Instance.gameStateManager.SetGameStates(GameStates.mainMenu);
    }

    // Quits the game
    public void QuitButton()
    {
        Application.Quit();
    }
}
