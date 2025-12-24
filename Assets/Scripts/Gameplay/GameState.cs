using UnityEngine;

public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    GameOver,
    GameUI
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Current State")]
    [SerializeField] public int money = 0;
    [SerializeField] public int killedEnemy = 0;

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
        killedEnemy = PlayerPrefs.GetInt("KilledEnemies");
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
                Time.timeScale = 1f;
                break;
            case GameState.GameUI:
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
        SceneManagerr.Instance.OpenMainMenu();
    }

    public void StartGame()
    {
        SetState(GameState.Playing);
    }

    public void PauseGame()
    {
        SetState(GameState.Playing);
    }

    public void ResumeGame()
    {
        SetState(GameState.Playing);
    }

    public void GameOver()
    {
        UIManager.Instance.ShowGameOverUI();
    }

    public void AddMoney(int amount)
    {
        money+=amount;
        PlayerPrefs.SetInt("Money", money);
    }   

    public void AddKill()
    {
               killedEnemy++;
        PlayerPrefs.SetInt("KilledEnemies", killedEnemy);
    }
}
