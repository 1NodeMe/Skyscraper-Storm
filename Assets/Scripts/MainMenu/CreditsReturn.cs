using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsReturn : MonoBehaviour
{
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); // название сцены меню
    }
}