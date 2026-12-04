using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Managers")]
    public DialogueManager dialogueManager;
    public UIManager UIManager;
    public SaveDataManager saveDataManager;
    public GameStateManager gameStateManager;
    public EventSystemHandler eventSystemHandler;
    public QuestUIDisplay questUIDisplay;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
