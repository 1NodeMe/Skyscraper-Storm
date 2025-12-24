using UnityEngine;

public class MainMenu : MonoBehaviour
{

    public GameObject newGameBtn;
    public GameObject continueBtn;
    private void Start()
    {
        if(PlayerPrefs.HasKey("NewGame") || PlayerPrefs.GetInt("NewGame") == 1)
        {
           if(newGameBtn) newGameBtn.SetActive(false);
           if(continueBtn) continueBtn.SetActive(true);
        }
        else
        {
            if (newGameBtn) newGameBtn.SetActive(true);
            if (continueBtn) continueBtn.SetActive(false);
        }
    }
    public void Game()
    {
        SceneManagerr.Instance.OpenGameplay();
    }

    public void Menu()
    {
        SceneManagerr.Instance.OpenMainMenu();
    }

    public void Setings()
    {
        SceneManagerr.Instance.OpenSetings(false);
    }

    public void Credits()
    {
        SceneManagerr.Instance.OpenCreditScene();
    }

}
