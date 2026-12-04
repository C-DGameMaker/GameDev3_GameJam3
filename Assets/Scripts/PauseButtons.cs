using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseButtons : MonoBehaviour
{
    public GameObject firstButton;

    private void OnEnable()
    {
        GameManager.Instance.eventSystemHandler.SetButton(firstButton);
    }

    public void Resume()
    {
        GameManager.Instance.gameStateManager.SetGameStates(GameStates.gamePlay);
    }

    public void MainMenuButton()
    {
        SceneManager.LoadScene("MainMenuScene");
        GameManager.Instance.gameStateManager.SetGameStates(GameStates.mainMenu);
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}
