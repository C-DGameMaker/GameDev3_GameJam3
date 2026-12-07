using System;
using UnityEngine;
/// <summary>
/// Done by: Charlie Dobson
/// Changes the game states
/// </summary>
/// 
// The game states
public enum GameStates
{
    init,
    mainMenu,
    gamePlay,
    paused,
    gameWin,
    gameOver,

}

public class GameStateManager : MonoBehaviour
{
    [Header("Game States")]

    public GameStates currentState;
    public GameStates previousState;

    private void Start()
    {
        SetGameStates(GameStates.init);
    }

    // Sets the previous state to what was the current state, before setting the current state to the new state. 
    public void SetGameStates(GameStates newState)
    {
        previousState = currentState;
        currentState = newState;

        SwitchGameStates(newState);
    }

    // The switch statement for when the game states switch. 
    private void SwitchGameStates(GameStates switchedState)
    {
        switch (switchedState)
        {
            default:
                break;

            case GameStates.init: // Initalizes the game and sets the state to main menu
                SetGameStates(GameStates.mainMenu);
                GameManager.Instance.saveDataManager.PlayerData();
                break;

            case GameStates.mainMenu: // Hide all ui in UI manager
                GameManager.Instance.UIManager.HideAllUI();
                break;

            case GameStates.gamePlay: // Gameplay state lets you play the game
                GameManager.Instance.UIManager.GameplayUI();
                Time.timeScale = 1;
                break;

            case GameStates.paused: //Pause state pauses the game
                GameManager.Instance.UIManager.Pause();
                Time.timeScale = 0;
                break;

                // The bottom two didnt get used. 

            case GameStates.gameWin:
                break;

            case GameStates.gameOver:
                break;
        }

    }
}
