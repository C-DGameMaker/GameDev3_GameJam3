using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// Done by: Charlie Dobson
/// Managed the main menu buttons
/// </summary>
public class MainMenuButtonManager : MonoBehaviour
{
    public GameObject firstButton;

    // Sets the first button in the event system
    private void Start()
    {
        GameManager.Instance.eventSystemHandler.SetButton(firstButton);
    }

    // Starts the game by loading the gameplay scene and setting the state to gameplay
    public void StartButton()
    {
        SceneManager.LoadScene("GameplayScene");
        GameManager.Instance.gameStateManager.SetGameStates(GameStates.gamePlay);
    }

    // Quits
    public void QuitButton()
    {
        Application.Quit();
    }

}
