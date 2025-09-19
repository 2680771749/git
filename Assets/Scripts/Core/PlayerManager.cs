using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 玩家管理器，负责管理玩家状态和数据
/// </summary>
public class PlayerManager : MonoBehaviour
{
    // 单例实例
    public static PlayerManager Instance { get; private set; }
    
    // 当前玩家数据
    private PlayerData playerData;
    
    // 玩家属性
    public float Health => playerData.health;
    public float MaxHealth => playerData.maxHealth;
    public float Hunger => playerData.hunger;
    public float MaxHunger => playerData.maxHunger;
    public float Thirst => playerData.thirst;
    public float MaxThirst => playerData.maxThirst;
    public float Energy => playerData.energy;
    public float MaxEnergy => playerData.maxEnergy;
    public int Level => playerData.level;
    public int Experience => playerData.experience;
    public int Gold => playerData.gold;
    public string CurrentLocation => playerData.currentLocation;
    public float GameTime => playerData.gameTime;
    public int DaysPassed => playerData.daysPassed;
    
    /// <summary>
    /// 初始化玩家数据
    /// </summary>
    private void InitializePlayerData()
    {
        playerData = new PlayerData
        {
            skills = new Dictionary<string, float>(),
            attributes = new Dictionary<string, float>(),
            gameFlags = new Dictionary<string, bool>(),
            activeQuests = new List<QuestProgress>(),
            completedQuests = new List<string>(),
            inventory = new List<InventoryItem>()
        };
    }
    
    /// <summary>
    /// 加载玩家数据
    /// </summary>
    public void LoadPlayerData(PlayerData data)
    {
        if (data == null)
        {
            Debug.LogError("尝试加载空的玩家数据");
            return;
        }
        
        playerData = data;
        
        // 确保所有字典和列表已初始化
        playerData.skills ??= new Dictionary<string, float>();
        playerData.attributes ??= new Dictionary<string, float>();
        playerData.gameFlags ??= new Dictionary<string, bool>();
        playerData.activeQuests ??= new List<QuestProgress>();
        playerData.completedQuests ??= new List<string>();
        playerData.inventory ??= new List<InventoryItem>();
    }
    
    /// <summary>
    /// 获取玩家数据
    /// </summary>
    public PlayerData GetPlayerData()
    {
        return playerData;
    }
    
    #region 玩家状态管理
    
    /// <summary>
    /// 修改玩家生命值
    /// </summary>
    public void ModifyHealth(float amount)
    {
        playerData.health = Mathf.Clamp(playerData.health + amount, 0, playerData.maxHealth);
        
        // 检查玩家是否死亡
        if (playerData.health <= 0)
        {
            GameManager.Instance.GameOver(false);
        }
    }
    
    /// <summary>
    /// 修改玩家饥饿值
    /// </summary>
    public void ModifyHunger(float amount)
    {
        playerData.hunger = Mathf.Clamp(playerData.hunger + amount, 0, playerData.maxHunger);
        
        // 如果饥饿值为0，开始减少生命值
        if (playerData.hunger <= 0)
        {
            ModifyHealth(-Time.deltaTime * 0.1f); // 每秒减少0.1生命值
        }
    }
    
    /// <summary>
    /// 修改玩家口渴值
    /// </summary>
    public void ModifyThirst(float amount)
    {
        playerData.thirst = Mathf.Clamp(playerData.thirst + amount, 0, playerData.maxThirst);
        
        // 如果口渴值为0，开始减少生命值
        if (playerData.thirst <= 0)
        {
            ModifyHealth(-Time.deltaTime * 0.2f); // 每秒减少0.2生命值
        }
    }
    
    /// <summary>
    /// 修改玩家精力值
    /// </summary>
    public void ModifyEnergy(float amount)
    {
        playerData.energy = Mathf.Clamp(playerData.energy + amount, 0, playerData.maxEnergy);
    }
    
    /// <summary>
    /// 修改玩家金钱
    /// </summary>
    public void ModifyGold(int amount)
    {
        playerData.gold = Mathf.Max(0, playerData.gold + amount);
    }
    
    /// <summary>
    /// 修改玩家经验值
    /// </summary>
    public void ModifyExperience(int amount)
    {
        playerData.experience += amount;
        
        // 检查是否升级
        CheckLevelUp();
    }
    
    /// <summary>
    /// 检查玩家是否升级
    /// </summary>
    private void CheckLevelUp()
    {
        int expRequired = GetExperienceRequiredForNextLevel();
        
        if (playerData.experience >= expRequired)
        {
            playerData.level++;
            playerData.experience -= expRequired;
            
            // 升级奖励
            playerData.maxHealth += 10;
            playerData.health = playerData.maxHealth;
            playerData.maxEnergy += 5;
            playerData.energy = playerData.maxEnergy;
            
            Debug.Log($"玩家升级到 {playerData.level} 级！");
            
            // 检查是否还需要升级（获得大量经验时可能连续升级）
            CheckLevelUp();
        }
    }
    
    /// <summary>
    /// 获取升级所需经验
    /// </summary>
    private int GetExperienceRequiredForNextLevel()
    {
        // 简单经验公式：100 * 当前等级^2
        return 100 * playerData.level * playerData.level;
    }
    
    /// <summary>
    /// 更新游戏时间
    /// </summary>
    public void UpdateGameTime(float deltaTime)
    {
        playerData.gameTime += deltaTime;
        
        // 检查是否过了一天（24小时）
        if (playerData.gameTime >= 24f)
        {
            playerData.gameTime -= 24f;
            playerData.daysPassed++;
            
            // 每天减少的生存属性
            ModifyHunger(-20f); // 每天减少20饥饿值
            ModifyThirst(-30f); // 每天减少30口渴值
        }
    }
    
    /// <summary>
    /// 改变玩家位置
    /// </summary>
    public void ChangeLocation(string newLocation)
    {
        playerData.currentLocation = newLocation;
    }
    
    #endregion
    
    #region 物品管理
    
    /// <summary>
    /// 添加物品到物品栏
    /// </summary>
    public bool AddItemToInventory(string itemId, int quantity = 1, Dictionary<string, string> properties = null)
    {
        // 查找物品栏中是否已有该物品
        for (int i = 0; i < playerData.inventory.Count; i++)
        {
            if (playerData.inventory[i].itemId == itemId)
            {
                // 更新数量
                InventoryItem item = playerData.inventory[i];
                item.quantity += quantity;
                playerData.inventory[i] = item;
                return true;
            }
        }
        
        // 如果没有找到，添加新物品
        playerData.inventory.Add(new InventoryItem
        {
            itemId = itemId,
            quantity = quantity,
            properties = properties ?? new Dictionary<string, string>()
        });
        
        return true;
    }
    
    /// <summary>
    /// 从物品栏移除物品
    /// </summary>
    public bool RemoveItemFromInventory(string itemId, int quantity = 1)
    {
        // 查找物品栏中是否已有该物品
        for (int i = 0; i < playerData.inventory.Count; i++)
        {
            if (playerData.inventory[i].itemId == itemId)
            {
                // 检查数量是否足够
                if (playerData.inventory[i].quantity >= quantity)
                {
                    // 更新数量
                    InventoryItem item = playerData.inventory[i];
                    item.quantity -= quantity;
                    
                    // 如果数量为0，移除物品
                    if (item.quantity <= 0)
                    {
                        playerData.inventory.RemoveAt(i);
                    }
                    else
                    {
                        playerData.inventory[i] = item;
                    }
                    
                    return true;
                }
                else
                {
                    // 数量不足
                    return false;
                }
            }
        }
        
        // 没有找到该物品
        return false;
    }
    
    /// <summary>
    /// 检查物品栏中是否有指定物品
    /// </summary>
    public bool HasItemInInventory(string itemId, int quantity = 1)
    {
        foreach (InventoryItem item in playerData.inventory)
        {
            if (item.itemId == itemId && item.quantity >= quantity)
            {
                return true;
            }
        }
        
        return false;
    }
    
    /// <summary>
    /// 获取物品数量
    /// </summary>
    public int GetItemCount(string itemId)
    {
        foreach (InventoryItem item in playerData.inventory)
        {
            if (item.itemId == itemId)
            {
                return item.quantity;
            }
        }
        
        return 0;
    }
    
    #endregion
    
    #region 技能和属性管理
    
    /// <summary>
    /// 提高技能等级
    /// </summary>
    public void ImproveSkill(string skillId, float amount)
    {
        if (playerData.skills.ContainsKey(skillId))
        {
            playerData.skills[skillId] += amount;
        }
        else
        {
            playerData.skills[skillId] = amount;
        }
    }
    
    /// <summary>
    /// 获取技能等级
    /// </summary>
    public float GetSkillLevel(string skillId)
    {
        if (playerData.skills.TryGetValue(skillId, out float level))
        {
            return level;
        }
        
        return 0f;
    }
    
    /// <summary>
    /// 修改玩家属性
    /// </summary>
    public void ModifyAttribute(string attributeId, float amount)
    {
        if (playerData.attributes.ContainsKey(attributeId))
        {
            playerData.attributes[attributeId] += amount;
        }
        else
        {
            playerData.attributes[attributeId] = amount;
        }
    }
    
    /// <summary>
    /// 获取玩家属性值
    /// </summary>
    public float GetAttributeValue(string attributeId)
    {
        if (playerData.attributes.TryGetValue(attributeId, out float value))
        {
            return value;
        }
        
        return 0f;
    }
    
    #endregion
    
    #region 任务管理
    
    /// <summary>
    /// 开始新任务
    /// </summary>
    public void StartQuest(string questId)
    {
        // 检查是否已经完成过这个任务
        if (playerData.completedQuests.Contains(questId))
        {
            Debug.LogWarning($"任务 {questId} 已经完成过，不能再次开始");
            return;
        }
        
        // 检查是否已经在进行这个任务
        foreach (QuestProgress quest in playerData.activeQuests)
        {
            if (quest.questId == questId)
            {
                Debug.LogWarning($"任务 {questId} 已经在进行中");
                return;
            }
        }
        
        // 添加新任务
        playerData.activeQuests.Add(new QuestProgress
        {
            questId = questId,
            currentStep = 0,
            objectives = new Dictionary<string, int>()
        });
        
        Debug.Log($"已开始任务: {questId}");
    }
    
    /// <summary>
    /// 更新任务目标进度
    /// </summary>
    public void UpdateQuestObjective(string questId, string objectiveId, int amount = 1)
    {
        for (int i = 0; i < playerData.activeQuests.Count; i++)
        {
            if (playerData.activeQuests[i].questId == questId)
            {
                QuestProgress quest = playerData.activeQuests[i];
                
                if (quest.objectives.ContainsKey(objectiveId))
                {
                    quest.objectives[objectiveId] += amount;
                }
                else
                {
                    quest.objectives[objectiveId] = amount;
                }
                
                playerData.activeQuests[i] = quest;
                return;
            }
        }
        
        Debug.LogWarning($"找不到任务 {questId}，无法更新目标进度");
    }
    
    /// <summary>
    /// 完成任务
    /// </summary>
    public void CompleteQuest(string questId)
    {
        for (int i = 0; i < playerData.activeQuests.Count; i++)
        {
            if (playerData.activeQuests[i].questId == questId)
            {
                // 添加到已完成任务列表
                playerData.completedQuests.Add(questId);
                
                // 从进行中任务列表移除
                playerData.activeQuests.RemoveAt(i);
                
                Debug.Log($"任务完成: {questId}");
                return;
            }
        }
        
        Debug.LogWarning($"找不到任务 {questId}，无法完成");
    }
    
    #endregion
    
    #region 游戏标志管理
    
    /// <summary>
    /// 设置游戏标志
    /// </summary>
    public void SetGameFlag(string flagId, bool value)
    {
        if (playerData.gameFlags.ContainsKey(flagId))
        {
            playerData.gameFlags[flagId] = value;
        }
        else
        {
            playerData.gameFlags.Add(flagId, value);
        }
    }
    
    /// <summary>
    /// 获取游戏标志状态
    /// </summary>
    public bool GetGameFlag(string flagId)
    {
        if (playerData.gameFlags.TryGetValue(flagId, out bool value))
        {
            return value;
        }
        
        return false;
    }
    
    #endregion
}