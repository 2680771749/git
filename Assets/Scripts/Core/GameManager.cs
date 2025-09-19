using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 游戏管理器，负责管理游戏的核心逻辑和状态
/// 使用单例模式确保全局只有一个实例
/// </summary>
public class GameManager : MonoBehaviour
{
    // 单例实例
    public static GameManager Instance { get; private set; }

    [Header("游戏设置")]
    [SerializeField] private bool autoSaveEnabled = true;
    [SerializeField] private float autoSaveInterval = 300f; // 5分钟自动保存一次

    [Header("游戏状态")]
    [SerializeField] private GameState currentGameState = GameState.MainMenu;

    // 当前游戏存档ID
    private int currentSaveId = -1;
    
    // 自动保存计时器
    private float autoSaveTimer = 0f;

    // 游戏状态枚举
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    private void Awake()
    {
        // 单例模式实现
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 初始化游戏
        InitializeGame();
    }

    private void Update()
    {
        // 只有在游戏进行中且启用了自动保存时才计时
        if (currentGameState == GameState.Playing && autoSaveEnabled)
        {
            autoSaveTimer += Time.deltaTime;
            
            // 达到自动保存间隔时保存游戏
            if (autoSaveTimer >= autoSaveInterval)
            {
                AutoSaveGame();
                autoSaveTimer = 0f;
            }
        }
    }

    /// <summary>
    /// 初始化游戏
    /// </summary>
    private void InitializeGame()
    {
        // 加载游戏设置
        LoadGameSettings();
        
        // 初始化游戏系统
        InitializeSystems();
    }

    /// <summary>
    /// 加载游戏设置
    /// </summary>
    private void LoadGameSettings()
    {
        // 从PlayerPrefs加载设置
        autoSaveEnabled = PlayerPrefs.GetInt("AutoSave", 1) == 1;
    }

    /// <summary>
    /// 初始化游戏系统
    /// </summary>
    private void InitializeSystems()
    {
        // 初始化各个游戏系统
        // 例如：事件系统、对话系统、战斗系统等
    }

    /// <summary>
    /// 创建新游戏
    /// </summary>
    public void CreateNewGame()
    {
        // 重置游戏状态
        PlayerData newPlayerData = new PlayerData
        {
            playerName = "冒险者",
            health = 100,
            maxHealth = 100,
            hunger = 100,
            maxHunger = 100,
            thirst = 100,
            maxThirst = 100,
            energy = 100,
            maxEnergy = 100,
            level = 1,
            experience = 0,
            gold = 0,
            inventory = new List<InventoryItem>(),
            currentLocation = "起始营地",
            gameTime = 0,
            daysPassed = 1
        };

        // 设置当前游戏状态
        currentGameState = GameState.Playing;
        
        // 生成新的存档ID
        currentSaveId = SaveSystem.GenerateNewSaveId();
        
        // 保存新游戏数据
        SaveGame(newPlayerData);
        
        Debug.Log($"创建了新游戏，存档ID: {currentSaveId}");
    }

    /// <summary>
    /// 加载游戏
    /// </summary>
    public void LoadGame(int saveId)
    {
        // 加载存档数据
        SaveData saveData = SaveSystem.LoadGame(saveId);
        
        if (saveData != null)
        {
            // 设置当前存档ID
            currentSaveId = saveId;
            
            // 加载玩家数据
            PlayerManager.Instance.LoadPlayerData(saveData.playerData);
            
            // 临时跳过世界数据加载
            Debug.Log("世界数据加载功能暂未实现");
            
            // 设置游戏状态为进行中
            currentGameState = GameState.Playing;
            
            Debug.Log($"加载了存档ID: {saveId}");
        }
        else
        {
            Debug.LogError($"无法加载存档ID: {saveId}");
        }
    }

    /// <summary>
    /// 保存游戏
    /// </summary>
    public void SaveGame(PlayerData playerData = null)
    {
        // 如果没有提供玩家数据，则获取当前玩家数据
        if (playerData == null)
        {
            playerData = PlayerManager.Instance.GetPlayerData();
        }
        
        // 创建空的世界数据
        WorldData worldData = new WorldData();
        
        // 创建存档数据
        SaveData saveData = new SaveData
        {
            saveId = currentSaveId,
            saveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            playerData = playerData,
            worldData = worldData
        };
        
        // 保存游戏
        SaveSystem.SaveGame(saveData);
        
        Debug.Log($"游戏已保存，存档ID: {currentSaveId}");
    }

    /// <summary>
    /// 自动保存游戏
    /// </summary>
    private void AutoSaveGame()
    {
        if (currentGameState == GameState.Playing)
        {
            SaveGame();
            Debug.Log("游戏已自动保存");
        }
    }

    /// <summary>
    /// 暂停游戏
    /// </summary>
    public void PauseGame()
    {
        if (currentGameState == GameState.Playing)
        {
            currentGameState = GameState.Paused;
            Time.timeScale = 0f;
            Debug.Log("游戏已暂停");
        }
    }

    /// <summary>
    /// 恢复游戏
    /// </summary>
    public void ResumeGame()
    {
        if (currentGameState == GameState.Paused)
        {
            currentGameState = GameState.Playing;
            Time.timeScale = 1f;
            Debug.Log("游戏已恢复");
        }
    }

    /// <summary>
    /// 游戏结束
    /// </summary>
    public void GameOver(bool isVictory)
    {
        currentGameState = GameState.GameOver;
        
        if (isVictory)
        {
            Debug.Log("游戏胜利！");
            // 显示胜利界面
        }
        else
        {
            Debug.Log("游戏失败！");
            // 显示失败界面
        }
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void QuitGame()
    {
        // 保存游戏
        if (currentGameState == GameState.Playing)
        {
            SaveGame();
        }
        
        // 退出游戏
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}