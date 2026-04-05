using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // ========== 移动相关 ==========
    private Rigidbody rb;
    private float horizontal;
    private float vertical;
    public int speed = 5;
    private bool canMove = false;      // 开始游戏后才能移动

    // ========== 收集相关 ==========
    public Text countText;
    private int count = 0;
    private int totalPickups = 14;     // 需要收集的总数

    // ========== 计时相关 ==========
    public Text timerText;
    private float elapsedTime = 0f;
    private bool isTiming = false;      // 开始游戏后才计时

    // ========== UI 面板和按钮 ==========
    public GameObject startPanel;               // 开始面板（包含开始/退出按钮）
    public Button startButton;                  // 开始按钮
    public Button exitButtonFromStartPanel;     // 开始面板上的退出按钮

    public Text winText;                        // 胜利时显示的文本
    public Button restartButton;                // 胜利时的重启按钮
    public Button exitButtonOnWin;              // 胜利时的退出按钮

    // ========== 初始化 ==========
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 初始状态：不能移动，不计时
        canMove = false;
        isTiming = false;

        // 隐藏胜利相关的UI
        if (winText != null) winText.gameObject.SetActive(false);
        if (restartButton != null) restartButton.gameObject.SetActive(false);
        if (exitButtonOnWin != null) exitButtonOnWin.gameObject.SetActive(false);

        // 显示开始面板
        if (startPanel != null) startPanel.SetActive(true);

        // 绑定按钮事件
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        if (exitButtonFromStartPanel != null)
            exitButtonFromStartPanel.onClick.AddListener(ExitGame);
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
        if (exitButtonOnWin != null)
            exitButtonOnWin.onClick.AddListener(ExitGame);

        // 更新UI显示初始值
        UpdateCountText();
        UpdateTimerDisplay();
    }

    void Update()
    {
        // 只有开始游戏后才能接收输入
        if (canMove)
        {
            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxis("Vertical");
        }

        // 只有开始游戏后才累加时间
        if (isTiming)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    void FixedUpdate()
    {
        if (canMove)
        {
            Vector3 force = new Vector3(horizontal, 0, vertical) * speed;
            rb.AddForce(force);
        }
    }

    // ========== 开始游戏 ==========
    public void StartGame()
    {
        // 隐藏开始面板
        if (startPanel != null) startPanel.SetActive(false);

        // 允许移动和计时
        canMove = true;
        isTiming = true;

        // 重置计时器（从0开始）
        elapsedTime = 0f;
        UpdateTimerDisplay();
    }

    // ========== 收集物品 ==========
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("iscollected"))
        {
            Destroy(other.gameObject);
            count++;
            UpdateCountText();

            if (count == totalPickups)
            {
                // 停止计时
                isTiming = false;
                // 禁止玩家移动
                canMove = false;
                // 显示胜利UI
                ShowWinUI();
            }
        }
    }

    private void UpdateCountText()
    {
        if (countText != null)
            countText.text = "Count : " + count;
    }

    // ========== 胜利界面 ==========
    private void ShowWinUI()
    {
        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "胜利！\n " + timerText.text;
        }
        if (restartButton != null)
            restartButton.gameObject.SetActive(true);
        if (exitButtonOnWin != null)
            exitButtonOnWin.gameObject.SetActive(true);
    }

    // ========== 计时显示 ==========
    private void UpdateTimerDisplay()
    {
        if (timerText == null) return;
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 100f) % 100f);
        timerText.text = string.Format("Time ：{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);
    }

    // ========== 重启游戏 ==========
    public void RestartGame()
    {
        // 重新加载当前场景
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ========== 退出游戏 ==========
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}