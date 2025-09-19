using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameSaveSystem
{
    private static string SaveDirectory => Application.persistentDataPath + "/saves/";
    private static string SaveExtension => ".save";

    public static int GetNextSaveId()
    {
        if (!Directory.Exists(SaveDirectory))
        {
            Directory.CreateDirectory(SaveDirectory);
            return 1;
        }

        string[] files = Directory.GetFiles(SaveDirectory, "*" + SaveExtension);
        return files.Length + 1;
    }

    public static void SaveGame(SaveData saveData)
    {
        if (!Directory.Exists(SaveDirectory))
        {
            Directory.CreateDirectory(SaveDirectory);
        }

        string savePath = SaveDirectory + "save_" + saveData.saveId + SaveExtension;
        string jsonData = JsonUtility.ToJson(saveData);
        File.WriteAllText(savePath, jsonData);
    }

    public static List<SaveData> GetAllSaves()
    {
        List<SaveData> saves = new List<SaveData>();

        if (!Directory.Exists(SaveDirectory))
        {
            return saves;
        }

        string[] files = Directory.GetFiles(SaveDirectory, "*" + SaveExtension);
        foreach (string file in files)
        {
            string jsonData = File.ReadAllText(file);
            SaveData save = JsonUtility.FromJson<SaveData>(jsonData);
            saves.Add(save);
        }

        return saves;
    }
}