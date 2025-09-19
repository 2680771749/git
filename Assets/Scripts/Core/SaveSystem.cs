using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 存档系统，负责游戏的保存和加载功能
/// </summary>
public static class SaveSystem
{
    // 存档文件夹路径
    private static readonly string SAVE_FOLDER = Path.Combine(Application.persistentDataPath, "Saves");
    
    /// <summary>
    /// 生成新的存档ID
    /// </summary>
    public static int GenerateNewSaveId()
    {
        if (!Directory.Exists(SAVE_FOLDER))
        {
            Directory.CreateDirectory(SAVE_FOLDER);
        }
        
        // 查找最大的存档ID
        int maxId = 0;
        foreach (string file in Directory.GetFiles(SAVE_FOLDER, "*.save"))
        {
            string fileName = Path.GetFileNameWithoutExtension(file);
            if (int.TryParse(fileName, out int id))
            {
                maxId = Mathf.Max(maxId, id);
            }
        }
        
        return maxId + 1;
    }
    
    /// <summary>
    /// 保存游戏
    /// </summary>
    public static void SaveGame(SaveData saveData)
    {
        if (!Directory.Exists(SAVE_FOLDER))
        {
            Directory.CreateDirectory(SAVE_FOLDER);
        }
        
        string savePath = Path.Combine(SAVE_FOLDER, $"{saveData.saveId}.save");
        
        BinaryFormatter formatter = new BinaryFormatter();
        using (FileStream stream = new FileStream(savePath, FileMode.Create))
        {
            formatter.Serialize(stream, saveData);
        }
        
        Debug.Log($"游戏已保存到: {savePath}");
    }
    
    /// <summary>
    /// 加载游戏
    /// </summary>
    public static SaveData LoadGame(int saveId)
    {
        string savePath = Path.Combine(SAVE_FOLDER, $"{saveId}.save");
        
        if (!File.Exists(savePath))
        {
            Debug.LogError($"存档文件不存在: {savePath}");
            return null;
        }
        
        BinaryFormatter formatter = new BinaryFormatter();
        try
        {
            using (FileStream stream = new FileStream(savePath, FileMode.Open))
            {
                return formatter.Deserialize(stream) as SaveData;
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"加载存档失败: {e.Message}");
            return null;
        }
    }
    
    /// <summary>
    /// 获取所有存档
    /// </summary>
    public static System.Collections.Generic.List<SaveData> GetAllSaves()
    {
        System.Collections.Generic.List<SaveData> saves = new System.Collections.Generic.List<SaveData>();
        
        if (!Directory.Exists(SAVE_FOLDER))
        {
            return saves;
        }
        
        foreach (string file in Directory.GetFiles(SAVE_FOLDER, "*.save"))
        {
            string fileName = Path.GetFileNameWithoutExtension(file);
            if (int.TryParse(fileName, out int saveId))
            {
                SaveData save = LoadGame(saveId);
                if (save != null)
                {
                    saves.Add(save);
                }
            }
        }
        
        return saves;
    }
    
    /// <summary>
    /// 删除存档
    /// </summary>
    public static bool DeleteSave(int saveId)
    {
        string savePath = Path.Combine(SAVE_FOLDER, $"{saveId}.save");
        
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            return true;
        }
        
        return false;
    }
}