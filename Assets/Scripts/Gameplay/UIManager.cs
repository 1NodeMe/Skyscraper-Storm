using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI coinTxt;
    public TextMeshProUGUI killTxt;

    public UIShowHideTweener pauseMenu;
    public UIShowHideTweener gameOver;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

    }
    public void UpdateUi()
    {
        int coins = GameManager.Instance.money;
        int kills = GameManager.Instance.killedEnemy;
        coinTxt.text = coins.ToString();
        killTxt.text = kills.ToString();
    }

    public void MenuOpen()
    {
        SceneManagerr.Instance.OpenMainMenu();
    }

    public void Restart()
    {
        SceneManagerr.Instance.OpenGameplay();
    }

    public void SettingsOpen()
    {
        SceneManagerr.Instance.OpenSetings(true);
    }

    public IEnumerator GameOver()
    {
        gameOver.Show();
        yield return new WaitForSeconds(1f);
        GameManager.Instance.SetState(GameState.GameOver);
    }

    public void ShowGameOverUI()
    {
        StartCoroutine(GameOver());
    }
}
