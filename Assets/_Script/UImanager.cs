using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject startPanel;
    public Button startButton;
    public Button exitButtonFromStartPanel;

    public Text timerText;
    public Text countText;

    public GameObject winPanel;
    public Text winText;
    public Button restartButton;
    public Button exitButtonOnWin;
    public Button nextLevelButton;

    public GameObject failPanel;
    public Button failRestartButton;
    public Button failExitButton;

    void Start()
    {
        startPanel.SetActive(true);
        winPanel.SetActive(false);

        startButton.onClick.AddListener(() => {
            startPanel.SetActive(false);
            GameManager.Instance.StartGame();
        });
        exitButtonFromStartPanel.onClick.AddListener(() => GameManager.Instance.ExitGame());

        restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
        exitButtonOnWin.onClick.AddListener(() => GameManager.Instance.ExitGame());
        nextLevelButton.onClick.AddListener(() => GameManager.Instance.LoadNextLevel());

        GameManager.Instance.OnTimerUpdate += UpdateTimerDisplay;
        GameManager.Instance.OnScoreUpdate += UpdateScoreDisplay;
        GameManager.Instance.OnGameWin += ShowWinUI;


        // 初始化失败面板（隐藏）
        if (failPanel != null) failPanel.SetActive(false);
        if (failRestartButton != null)
            failRestartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
        if (failExitButton != null)
            failExitButton.onClick.AddListener(() => GameManager.Instance.ExitGame());

        // 订阅失败事件
        GameManager.Instance.OnGameFail += ShowFailUI;
    }

    void UpdateTimerDisplay(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        int ms = Mathf.FloorToInt((timeInSeconds * 100f) % 100f);
        timerText.text = string.Format("Time : {0:00}:{1:00}:{2:00}", minutes, seconds, ms);
    }

    void UpdateScoreDisplay(int current, int total)
    {
        countText.text = "Count : " + current;
    }

    void ShowWinUI()
    {
        winPanel.SetActive(true);
        winText.text = "胜利！\n " + timerText.text;
    }
    void ShowFailUI()
    {
        if (failPanel != null) failPanel.SetActive(true);
        // 可选：在失败文本中显示当前时间或其他信息
    }
}
