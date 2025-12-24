using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class SceneManagerr : MonoBehaviour
{
    public static SceneManagerr Instance { get; private set; }

    [SerializeField] private string bootSceneName = "Boot";

    private string _targetSceneName;
    private UnityEngine.UI.Image progressBar;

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

// Публичный метод для переключения сцен через Boot
public IEnumerator LoadSceneAsyncWithBoot(string sceneName)
    {
        _targetSceneName = sceneName;
        yield return StartCoroutine(LoadBootThenTarget());
    }

    private IEnumerator LoadBootThenTarget()
    {
        // 1. Загружаем Boot (экран загрузки)
        yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(bootSceneName);

        // 2. Стартуем асинхронную загрузку целевой сцены в фоне
        AsyncOperation loadOp = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(_targetSceneName);
        loadOp.allowSceneActivation = false;
        progressBar = GameObject.Find("ProgressBar").GetComponent<UnityEngine.UI.Image>();
        // Здесь можно дергать UI Boot-сцены по прогрессу
        while (!loadOp.isDone)
        {
            float progress = Mathf.Clamp01(loadOp.progress / 0.9f);
            if(progressBar!= null) progressBar.fillAmount = progress;

            // когда загрузка почти закончена (0.9) – активируем сцену
            if (loadOp.progress >= 0.9f)
            {
                yield return new WaitForSeconds(1f); // Небольшая задержка для плавности
                loadOp.allowSceneActivation = true;
            }

            yield return new WaitForSeconds(0.1f); // Небольшая задержка для плавности
        }
    }

    // Старый sync-метод можно оставить, если нужно
    public void LoadScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    public void OpenGameplay()
    {
        StartCoroutine(LoadSceneAsyncWithBoot("SampleScene"));
        GameManager.Instance.SetState(GameState.Playing);
    }

    public void OpenMainMenu()
    {
        StartCoroutine(LoadSceneAsyncWithBoot("MainMenu"));
        GameManager.Instance.SetState(GameState.GameUI);
    }

    public void OpenSetings(bool fromGame)
    {
        StartCoroutine(LoadSceneAsyncWithBoot("Setings"));
        SaveManager.Instance.fromGame = fromGame;
        GameManager.Instance.SetState(GameState.GameUI);
    }
    public void OpenCreditScene()
    {
        StartCoroutine(LoadSceneAsyncWithBoot("Credits"));
        GameManager.Instance.SetState(GameState.GameUI);
    }

    public void OpenBootDirect()
    {
        LoadScene(bootSceneName);
    }
}
