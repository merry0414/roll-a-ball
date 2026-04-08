using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private bool isGameActive = false;
    private bool isGameOver = false;
    private bool isGameFailed = false;

    private int currentPickups = 0;
    [SerializeField] private int totalPickups = 14;   // 私有，由代码根据关卡设置

    private float elapsedTime = 0f;

    // 事件
    public System.Action<float> OnTimerUpdate;
    public System.Action<int, int> OnScoreUpdate;
    public System.Action OnGameWin;
    public System.Action OnGameFail;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // 注意：不添加 DontDestroyOnLoad，每个场景独立
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        SetTotalPickupsForScene(sceneName);
        // 确保初始计时显示为 0
        OnTimerUpdate?.Invoke(0f);
        // 初始分数显示
        OnScoreUpdate?.Invoke(currentPickups, totalPickups);
    }

    void Update()
    {
        if (isGameActive && !isGameOver && !isGameFailed)
        {
            elapsedTime += Time.deltaTime;
            OnTimerUpdate?.Invoke(elapsedTime);
        }
    }

    public void StartGame()
    {
        isGameActive = true;
        isGameOver = false;
        isGameFailed = false;
        currentPickups = 0;
        elapsedTime = 0f;
        OnTimerUpdate?.Invoke(0f);
        OnScoreUpdate?.Invoke(currentPickups, totalPickups);
    }

    public void CollectPickup()
    {
        if (!isGameActive || isGameOver || isGameFailed) return;

        currentPickups++;
        OnScoreUpdate?.Invoke(currentPickups, totalPickups);

        if (currentPickups >= totalPickups)
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        if (isGameFailed) return;
        isGameActive = false;
        isGameOver = true;
        OnGameWin?.Invoke();
    }

    public void FailGame()
    {
        if (!IsGameActive()) return;
        isGameActive = false;
        isGameFailed = true;
        OnGameFail?.Invoke();
    }

    public bool IsGameActive()
    {
        return isGameActive && !isGameOver && !isGameFailed;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        string next = GetNextLevelName();
        SceneManager.LoadScene(next);
    }

    private string GetNextLevelName()
    {
        string current = SceneManager.GetActiveScene().name;
        switch (current)
        {
            case "Level1": return "Level2";
            case "Level2": return "Level3";
            case "Level3": return "Level1";   // 第三关后回到第一关，你可以改成 "Credits"
            default: return "Level1";
        }
    }

    private void SetTotalPickupsForScene(string sceneName)
    {
        switch (sceneName)
        {
            case "Level1": totalPickups = 14; break;
            case "Level2": totalPickups = 14; break;
            case "Level3": totalPickups = 16; break;
            default: totalPickups = 10; break;
        }
        currentPickups = 0;
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}