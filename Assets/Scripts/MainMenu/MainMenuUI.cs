using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public static MainMenu Instance { get; private set; }

    public GameObject newGameBtn;
    public GameObject continueBtn;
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
    private void Start()
    {
        if(PlayerPrefs.HasKey("NewGame") || PlayerPrefs.GetInt("NewGame") == 1)
        {
            newGameBtn.SetActive(false);
            continueBtn.SetActive(true);
        }
        else
        {
            newGameBtn.SetActive(true);
            continueBtn.SetActive(false);
        }
    }
    void Update()
    {
        
    }
}
