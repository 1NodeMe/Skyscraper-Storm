using UnityEngine;

public class GameplayManager: MonoBehaviour
{
    public GameObject player;
    void Start()
    {
        IntalizeGame();
    }

    public void IntalizeGame()
    {
        player = GameObject.FindWithTag("Player");
        AHealth playerHealth = player.GetComponent<AHealth>();
        playerHealth.ResetHealth(); // Респавн игрока с полным здоровьем


    }

    // Update is called once per frame
    void Update()
    {
        HandleGameState();
    }

    public void HandleGameState()
    {
        var gameState = GameManager.Instance.CurrentState;
        switch (gameState)
        {
            case GameState.MainMenu:
                // Handle main menu logic
                break;
            case GameState.Playing:
                // Handle playing logic
                break;
            case GameState.Paused:
                // Handle paused logic
                break;
            case GameState.GameOver:
                // Handle game over logic
                break;
            case GameState.GameActive:
                // Handle active game logic
                break;
        }
    }
}
