using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class SceneManager : MonoBehaviour
{
    public static SceneManager Instance { get; private set; }

    [SerializeField] private string bootSceneName = "Boot";

    private string _targetSceneName;
    private Image progressBar;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        progressBar = GameObject.Find("ProgressBar").GetComponent<Image>();

    }

// Публичный метод для переключения сцен через Boot
public void LoadSceneAsyncWithBoot(string sceneName)
    {
        _targetSceneName = sceneName;
        StartCoroutine(LoadBootThenTarget());
    }

    private IEnumerator LoadBootThenTarget()
    {
        // 1. Загружаем Boot (экран загрузки)
        yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(bootSceneName);

        // 2. Стартуем асинхронную загрузку целевой сцены в фоне
        AsyncOperation loadOp = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(_targetSceneName);
        loadOp.allowSceneActivation = false;

        // Здесь можно дергать UI Boot-сцены по прогрессу
        while (!loadOp.isDone)
        {
            float progress = Mathf.Clamp01(loadOp.progress / 0.9f);
            // пример: LoadingUI.Instance.SetProgress(progress);

            // когда загрузка почти закончена (0.9) – активируем сцену
            if (loadOp.progress >= 0.9f)
            {
                loadOp.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    // Старый sync-метод можно оставить, если нужно
    public void LoadScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    public void OpenGameplay()
    {
        LoadSceneAsyncWithBoot("SampleScene");
    }

    public void OpenMainMenu()
    {
        LoadSceneAsyncWithBoot("MainMenu");
    }

    public void OpenSetings()
    {
        LoadSceneAsyncWithBoot("Setings");
    }

    public void OpenBootDirect()
    {
        LoadScene(bootSceneName);
    }
}
