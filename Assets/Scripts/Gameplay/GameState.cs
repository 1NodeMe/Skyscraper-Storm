using UnityEngine;

public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    GameOver,
    GameActive
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Current State")]
    [SerializeField] public int money = 0; 
    
    [SerializeField] private GameState currentState = GameState.MainMenu;

    public GameState CurrentState => currentState;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
money = PlayerPrefs.GetInt("Money");
    }
    public void SetState(GameState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
        HandleStateChanged(newState);
    }

    private void HandleStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.MainMenu:
                Time.timeScale = 1f;
                break;
            case GameState.Playing:
            case GameState.GameActive:
                Time.timeScale = 1f;
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                break;
            case GameState.GameOver:
                Time.timeScale = 0f;
                break;
        }
    }

    public void GoToMainMenu()
    {
        SetState(GameState.MainMenu);
    }

    public void StartGame()
    {
        bool isFirstGame = PlayerPrefs.GetInt("NewGame") == 1;
        if(isFirstGame)
        {
            ResumeGame();
        }
        else
        {
            {   PlayerPrefs.SetInt("NewGame", 1); }
            StartNewGame();
        }
    }

    public void PauseGame()
    {
        SetState(GameState.Paused);
    }

    public void ResumeGame()
    {
        SetState(GameState.Playing);
    }

    public void GameOver()
    {
        SetState(GameState.GameOver);
        //Вызов результатов
    }

    public void AddMoney(int amount)
    {
        amount++;
        PlayerPrefs.SetInt("Money", money);
    }   
    
    public void ResetSaves()
    {
        //Money
        money = 0;
        PlayerPrefs.SetInt("Money", money);

        //Other saves can be added here
    }

    public void StartNewGame()
        {
        ResetSaves();
        SetState(GameState.Playing);
    }
}
