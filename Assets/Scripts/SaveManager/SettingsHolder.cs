using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SettingsHolder : MonoBehaviour
{

    /*
     * Audio slider
     * Brightness slider
     */
    public Slider audioSlider;
    public Slider brightnessSlider;
    public bool fromGame;

    public void Start()
    {
        SaveManager.Instance.LoadSave();
    }

    public void SaveParams()
    {
        AudioListener.volume = audioSlider.value;
        PlayerPrefs.SetFloat("Loud", audioSlider.value);
        PlayerPrefs.SetFloat("Bright", brightnessSlider.value);
        SaveManager.Instance.SaveGame();
    }

    public void Back()
    {
SaveParams();
        if (!fromGame)
        {
            SceneManagerr.Instance.OpenMainMenu();
        }
        else
        {
            SceneManagerr.Instance.OpenGameplay();
        }
        }
}
