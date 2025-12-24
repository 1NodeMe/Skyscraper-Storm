using JetBrains.Annotations;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    /*
     * We will save:
     * Settings:
     * - Loudness "Loud"
     * - Brightness "Bright"
     * GameState:
     * - MoneyCount "Money"
     * - killedEnemiesCount "KilledEnemies"
     */

    public static SaveManager Instance {  get; private set; }

    public bool fromGame = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SaveGame()
    {
        // Implement saving logic here
        Debug.Log("Game Saved!");
        PlayerPrefs.Save();
    }

    public void LoadSave()
    {
        //
                float loudness = PlayerPrefs.GetFloat("Loud", 1.0f);
                float brightness = PlayerPrefs.GetFloat("Bright", 1.0f);
                int money = PlayerPrefs.GetInt("Money");
                int killedEnemies = PlayerPrefs.GetInt("KilledEnemies");
        SettingsHolder settings = FindFirstObjectByType<SettingsHolder>();
        //
        GameManager.Instance.money = money;
        GameManager.Instance.killedEnemy = killedEnemies;
        if(settings)settings.audioSlider.value = loudness;
        if (settings)settings.brightnessSlider.value = brightness;
        if (settings) settings.fromGame = fromGame;
       Debug.Log("Game Loaded!");
    }

    public void ResetGame()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Game Reset!");
    }
}
