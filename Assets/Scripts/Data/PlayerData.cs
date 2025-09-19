using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家数据类，存储玩家的所有状态信息
/// </summary>
[Serializable]
public class PlayerData
{
    // 基本信息
    public string playerName;
    public int level;
    public int experience;
    public int gold;
    
    // 生存属性
    public float health;
    public float maxHealth;
    public float hunger;
    public float maxHunger;
    public float thirst;
    public float maxThirst;
    public float energy;
    public float maxEnergy;
    
    // 位置信息
    public string currentLocation;
    public UnityEngine.Vector3 position;
    
    // 时间信息
    public float gameTime; // 游戏内时间（小时）
    public int daysPassed; // 已过去的天数
    
    // 物品栏
    public List<InventoryItem> inventory;
    
    // 技能和属性
    public Dictionary<string, float> skills;
    public Dictionary<string, float> attributes;
    
    // 任务进度
    public List<QuestProgress> activeQuests;
    public List<string> completedQuests;
    
    // 游戏进度
    public Dictionary<string, bool> gameFlags;
    
    // 构造函数
    public PlayerData()
    {
        inventory = new List<InventoryItem>();
        skills = new Dictionary<string, float>();
        attributes = new Dictionary<string, float>();
        activeQuests = new List<QuestProgress>();
        completedQuests = new List<string>();
        gameFlags = new Dictionary<string, bool>();
    }
}



/// <summary>
/// 物品栏物品
/// </summary>
[Serializable]
public struct InventoryItem
{
    public string itemId;
    public int quantity;
    public Dictionary<string, string> properties;
}

/// <summary>
/// 任务进度
/// </summary>
[Serializable]
public struct QuestProgress
{
    public string questId;
    public int currentStep;
    public Dictionary<string, int> objectives;
}