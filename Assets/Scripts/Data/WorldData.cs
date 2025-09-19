using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 世界数据类，存储游戏世界的状态信息
/// </summary>
[Serializable]
public class WorldData
{
    // 世界时间
    public float worldTime; // 游戏内时间（小时）
    public int worldDay; // 游戏内天数
    
    // 天气系统
    public string currentWeather;
    public float weatherTimer;
    public string nextWeather;
    
    // 世界状态
    public Dictionary<string, bool> worldFlags;
    public Dictionary<string, int> worldCounters;
    
    // NPC状态
    public Dictionary<string, NPCData> npcStates;
    
    // 地点状态
    public Dictionary<string, LocationData> locationStates;
    
    // 构造函数
    public WorldData()
    {
        worldFlags = new Dictionary<string, bool>();
        worldCounters = new Dictionary<string, int>();
        npcStates = new Dictionary<string, NPCData>();
        locationStates = new Dictionary<string, LocationData>();
    }
}

/// <summary>
/// NPC数据
/// </summary>
[Serializable]
public struct NPCData
{
    public string npcId;
    public Vector3 position;
    public string currentState;
    public Dictionary<string, int> relationshipValues;
    public Dictionary<string, bool> flags;
}

/// <summary>
/// 地点数据
/// </summary>
[Serializable]
public struct LocationData
{
    public string locationId;
    public Dictionary<string, bool> discoveredAreas;
    public Dictionary<string, int> interactionCounts;
    public Dictionary<string, bool> flags;
}