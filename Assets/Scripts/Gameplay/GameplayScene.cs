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
        playerHealth.ResetHealth();
        
        if(PlayerPrefs.GetInt("NewGame") != 1)
        {
            PlayerPrefs.SetInt("NewGame", 1);
            PlayerPrefs.SetInt("Money", 0);
            PlayerPrefs.SetInt("KilledEnemies", 0);
            PlayerPrefs.Save();
        }

        SaveManager.Instance.LoadSave();
        UIManager.Instance.UpdateUi();

    }

   
}
