using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

/// <summary>
/// 主菜单控制器，负责处理主菜单的所有功能
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("菜单面板")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject loadGamePanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private GameObject helpPanel;

    [Header("存档按钮预制体")]
    [SerializeField] private GameObject saveSlotPrefab;
    [SerializeField] private Transform saveSlotContainer;

    [Header("音频")]
    [SerializeField] private AudioSource menuAudioSource;
    [SerializeField] private AudioClip buttonClickSound;

    private void Start()
    {
        // 初始化时只显示主菜单
        ShowMainMenu();
    }

    #region 面板显示控制

    /// <summary>
    /// 显示主菜单
    /// </summary>
    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(false);
        creditsPanel.SetActive(false);
        leaderboardPanel.SetActive(false);
        helpPanel.SetActive(false);
        PlayButtonSound();
    }

    /// <summary>
    /// 显示设置面板
    /// </summary>
    public void ShowSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
        loadGamePanel.SetActive(false);
        creditsPanel.SetActive(false);
        leaderboardPanel.SetActive(false);
        helpPanel.SetActive(false);
        PlayButtonSound();
    }

    /// <summary>
    /// 显示读档面板
    /// </summary>
    public void ShowLoadGame()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(true);
        creditsPanel.SetActive(false);
        leaderboardPanel.SetActive(false);
        helpPanel.SetActive(false);
        PlayButtonSound();

        // 加载存档列表
        LoadSaveFiles();
    }

    /// <summary>
    /// 显示制作人员名单
    /// </summary>
    public void ShowCredits()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(false);
        creditsPanel.SetActive(true);
        leaderboardPanel.SetActive(false);
        helpPanel.SetActive(false);
        PlayButtonSound();
    }

    /// <summary>
    /// 显示排行榜面板
    /// </summary>
    public void ShowLeaderboard()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(false);
        creditsPanel.SetActive(false);
        leaderboardPanel.SetActive(true);
        helpPanel.SetActive(false);
        PlayButtonSound();
        
        // 加载排行榜数据
        LoadLeaderboardData();
    }

    /// <summary>
    /// 显示帮助面板
    /// </summary>
    public void ShowHelp()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(false);
        creditsPanel.SetActive(false);
        leaderboardPanel.SetActive(false);
        helpPanel.SetActive(true);
        PlayButtonSound();
    }

    #endregion

    #region 游戏功能

    /// <summary>
    /// 开始新游戏
    /// </summary>
    public void StartNewGame()
    {
        PlayButtonSound();
        
        // 创建带随机分数的新存档
        int randomScore = Random.Range(100, 10000);
        string saveName = $"新存档_{System.DateTime.Now:MMdd_HHmm}";
        
        // 创建存档数据
        // 创建测试存档数据
        SaveData newSave = new SaveData();
        newSave.saveId = Random.Range(1, 1000);
        newSave.saveName = saveName;
        newSave.score = randomScore;
        newSave.saveDate = System.DateTime.Now.ToString("yyyy/MM/dd HH:mm");
        
        // 输出测试存档信息
        Debug.Log("测试存档信息:");
        Debug.Log("ID: " + newSave.saveId);
        Debug.Log("名称: " + newSave.saveName);
        Debug.Log("分数: " + newSave.score);
        Debug.Log("时间: " + newSave.saveDate);
        
        // 显示存档创建成功
        Debug.Log($"新存档创建成功！名称: {saveName}, 分数: {randomScore}");
        
        // 加载游戏场景
        SceneManager.LoadScene("GameScene");
    }

    /// <summary>
    /// 加载存档列表
    /// </summary>
    private void LoadSaveFiles()
    {
        // 确保容器存在
        if (saveSlotContainer == null)
        {
            Debug.LogError("saveSlotContainer未分配，将自动创建");
            saveSlotContainer = new GameObject("SaveSlotContainer").transform;
            saveSlotContainer.SetParent(transform);
        }

        // 清空现有存档槽
        foreach (Transform child in saveSlotContainer)
        {
            if(child != null) Destroy(child.gameObject);
        }

        // 获取所有存档
        // 获取测试存档列表
        List<SaveData> saves = new List<SaveData>();
        
        SaveData save1 = new SaveData();
        save1.saveId = 1;
        save1.saveName = "测试存档1";
        save1.score = 1000;
        save1.saveDate = "2025/09/17 01:00";
        saves.Add(save1);
        
        SaveData save2 = new SaveData();
        save2.saveId = 2;
        save2.saveName = "测试存档2";
        save2.score = 2000;
        save2.saveDate = "2025/09/17 02:00";
        saves.Add(save2);

        if (saves.Count == 0)
        {
            // 如果没有存档，显示提示
            GameObject noSaveSlot = Instantiate(saveSlotPrefab, saveSlotContainer);
            noSaveSlot.GetComponentInChildren<TextMeshProUGUI>().text = "没有找到存档";
            noSaveSlot.GetComponent<Button>().interactable = false;
        }
        else
        {
            // 为每个存档创建一个按钮
            foreach (SaveData save in saves)
            {
                GameObject saveSlot = Instantiate(saveSlotPrefab, saveSlotContainer);
                saveSlot.GetComponentInChildren<TextMeshProUGUI>().text = $"存档 {save.saveId} - {save.saveDate}";
                
                // 添加点击事件
                saveSlot.GetComponent<Button>().onClick.AddListener(() => LoadGame(save.saveId));
            }
        }
    }

    /// <summary>
    /// 加载指定ID的游戏存档
    /// </summary>
    public void LoadGame(int saveId)
    {
        PlayButtonSound();
        // 加载存档
        GameManager.Instance.LoadGame(saveId);
        // 加载游戏场景
        SceneManager.LoadScene("GameScene");
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void QuitGame()
    {
        PlayButtonSound();
        Debug.Log("退出游戏");
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    /// <summary>
    /// 播放按钮音效
    /// </summary>
    private void PlayButtonSound()
    {
        if (menuAudioSource != null && buttonClickSound != null)
        {
            menuAudioSource.PlayOneShot(buttonClickSound);
        }
    }

    /// <summary>
    /// 加载排行榜数据
    /// </summary>
    private void LoadLeaderboardData()
    {
        // 确保容器存在
        if (saveSlotContainer == null)
        {
            Debug.LogError("saveSlotContainer未分配，将自动创建");
            saveSlotContainer = new GameObject("SaveSlotContainer").transform;
            saveSlotContainer.SetParent(transform);
        }

        // 清空现有排行榜条目
        foreach (Transform child in saveSlotContainer)
        {
            if(child != null) Destroy(child.gameObject);
        }

        // 从存档系统获取所有存档数据
        List<SaveData> saves = SaveSystem.GetAllSaves();
        
        // 按分数从高到低排序
        saves.Sort((a, b) => b.score.CompareTo(a.score));
        
        // 创建排行榜条目
        for (int i = 0; i < saves.Count; i++)
        {
            SaveData save = saves[i];
            GameObject entryObj = Instantiate(saveSlotPrefab, saveSlotContainer);
            entryObj.GetComponentInChildren<TextMeshProUGUI>().text = 
                $"{i + 1}. {save.saveName} - 分数: {save.score} - {save.saveDate}";
            entryObj.GetComponent<Button>().interactable = false;
        }

        // 如果没有存档，显示提示
        if (saves.Count == 0)
        {
            GameObject noEntry = Instantiate(saveSlotPrefab, saveSlotContainer);
            noEntry.GetComponentInChildren<TextMeshProUGUI>().text = "暂无排行榜数据";
            noEntry.GetComponent<Button>().interactable = false;
        }
    }

    #endregion

    /// <summary>
    /// 排行榜条目数据结构
    /// </summary>
    // SaveData类已移动到Assets/Scripts/Data/SaveData.cs

    private class LeaderboardEntry
    {
        public string playerName;
        public int score;
        public int rank;

        public LeaderboardEntry(string name, int score)
        {
            this.playerName = name;
            this.score = score;
        }
    }
}