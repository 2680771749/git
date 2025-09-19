using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class SaveTest : MonoBehaviour
{
    [Header("UI元素")]
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button testButton;

    private void Start()
    {
        testButton.onClick.AddListener(TestSaveFunction);
    }

    private void TestSaveFunction()
    {
        // 生成随机测试数据
        int randomScore = Random.Range(100, 10000);
        string saveName = $"测试存档_{System.DateTime.Now:MMdd_HHmm}";
        
        // 创建存档数据
        SaveData testSave = new SaveData
        {
            saveId = Random.Range(1, 1000),
            saveName = saveName,
            score = randomScore,
            saveDate = System.DateTime.Now.ToString("yyyy/MM/dd HH:mm"),
            playerData = new PlayerData(),
            worldData = new WorldData()
        };
        
        // 实际调用SaveSystem保存
        SaveSystem.SaveGame(testSave);
        
        // 验证存档文件是否存在
        string savePath = Path.Combine(Application.persistentDataPath, "Saves", $"{testSave.saveId}.save");
        bool fileExists = File.Exists(savePath);
        
        string saveInfo = $"测试存档{(fileExists ? "成功" : "失败")}！\n" +
                         $"ID: {testSave.saveId}\n" +
                         $"名称: {testSave.saveName}\n" +
                         $"分数: {testSave.score}\n" +
                         $"时间: {testSave.saveDate}\n" +
                         $"路径: {savePath}";
        
        resultText.text = saveInfo;
        Debug.Log(saveInfo);
        
        // 输出详细路径信息
        Debug.Log($"存档目录: {Path.Combine(Application.persistentDataPath, "Saves")}");
        Debug.Log($"完整路径: {savePath}");
        
        if(!fileExists)
        {
            Debug.LogError(@"存档文件未生成！请检查:
1. SaveSystem.SaveGame()实现
2. 目录权限: " + Path.GetDirectoryName(savePath) + @"
3. 磁盘空间");
            
            #if UNITY_EDITOR
            // 在编辑器中尝试创建目录并打开
            Directory.CreateDirectory(Path.GetDirectoryName(savePath));
            UnityEditor.EditorUtility.RevealInFinder(savePath);
            #endif
        }
        else
        {
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.RevealInFinder(savePath);
            #endif
        }
    }
}