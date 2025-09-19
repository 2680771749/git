using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 世界管理器，负责管理游戏世界的状态和数据
/// </summary>
public class WorldManager : MonoBehaviour
{
    // 单例实例
    public static WorldManager Instance { get; private set; }
    
    // 当前世界数据
    private WorldData worldData;
    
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
        
        // 初始化世界数据
        InitializeWorldData();
    }
    
    /// <summary>
    /// 初始化世界数据
    /// </summary>
    private void InitializeWorldData()
    {
        worldData = new WorldData();
    }
    
    /// <summary>
    /// 加载世界数据
    /// </summary>
    public void LoadWorldData(WorldData data)
    {
        if (data == null)
        {
            Debug.LogError("尝试加载空的世界数据");
            return;
        }
        
        worldData = data;
        
        // 确保所有字典和列表已初始化
        if(worldData.worldFlags == null) worldData.worldFlags = new Dictionary<string, bool>();
        if(worldData.worldCounters == null) worldData.worldCounters = new Dictionary<string, int>();
        if(worldData.npcStates == null) worldData.npcStates = new Dictionary<string, NPCData>();
        if(worldData.locationStates == null) worldData.locationStates = new Dictionary<string, LocationData>();
    }
    
    /// <summary>
    /// 获取世界数据
    /// </summary>
    public WorldData GetWorldData()
    {
        return worldData;
    }
    
    /// <summary>
    /// 更新世界时间
    /// </summary>
    public void UpdateWorldTime(float deltaTime)
    {
        worldData.worldTime += deltaTime;
        
        // 检查是否过了一天（24小时）
        if (worldData.worldTime >= 24f)
        {
            worldData.worldTime -= 24f;
            worldData.worldDay++;
            
            // 每天的世界逻辑
            UpdateWorldState();
        }
    }
    
    /// <summary>
    /// 更新世界状态
    /// </summary>
    private void UpdateWorldState()
    {
        // 更新天气系统
        UpdateWeather();
        
        // 更新NPC状态
        UpdateNPCs();
    }
    
    /// <summary>
    /// 更新天气系统
    /// </summary>
    private void UpdateWeather()
    {
        // 简单的天气变化逻辑
        worldData.weatherTimer -= 1f;
        
        if (worldData.weatherTimer <= 0f)
        {
            // 随机选择新天气
            string[] weatherTypes = { "晴天", "多云", "雨天", "雷暴", "雾天" };
            worldData.nextWeather = weatherTypes[Random.Range(0, weatherTypes.Length)];
            worldData.weatherTimer = Random.Range(6f, 24f); // 6-24小时后天气变化
            
            Debug.Log($"天气将变为: {worldData.nextWeather} (在{worldData.weatherTimer}小时后)");
        }
        
        // 如果当前天气为空，立即设置天气
        if (string.IsNullOrEmpty(worldData.currentWeather))
        {
            worldData.currentWeather = worldData.nextWeather ?? "晴天";
            worldData.nextWeather = null;
        }
    }
    
    /// <summary>
    /// 更新NPC状态
    /// </summary>
    private void UpdateNPCs()
    {
        // 更新所有NPC的日常状态
        foreach (var npc in worldData.npcStates.Values)
        {
            // 这里可以添加NPC的日常行为逻辑
        }
    }
}