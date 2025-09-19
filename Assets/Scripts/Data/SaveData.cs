using System;

[Serializable]
public class SaveData
{
    public int saveId;
    public string saveName;
    public int score;
    public string saveDate;
    public PlayerData playerData;
    public WorldData worldData;
}