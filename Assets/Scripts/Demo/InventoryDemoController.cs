using UnityEngine;
using System.Collections;
using SurvivalEvolution.Core;
using SurvivalEvolution.Inventory;

namespace SurvivalEvolution.Demo
{
    /// <summary>
    /// 背包系统演示控制器
    /// 展示预制件和脚本两种使用方式的完整示例
    /// </summary>
    public class InventoryDemoController : MonoBehaviour
    {
        [Header("预制件方式")]
        public GameObject inventoryPanelPrefab;
        public bool spawnPrefabOnStart = true;
        
        [Header("脚本方式")]
        public bool useScriptApproach = false;
        private InventorySystem scriptInventory;
        
        [Header("演示设置")]
        public KeyCode toggleKey = KeyCode.I;
        public KeyCode addItemKey = KeyCode.A;
        public KeyCode removeItemKey = KeyCode.R;
        
        private GameObject spawnedPanel;
        private InventoryPanel panelComponent;

        void Start()
        {
            Debug.Log("=== 背包系统演示开始 ===");
            Debug.Log("按键说明:");
            Debug.Log("- I: 打开/关闭背包界面");
            Debug.Log("- A: 添加随机物品");
            Debug.Log("- R: 移除最后一个物品");
            
            if (useScriptApproach)
            {
                InitializeScriptApproach();
            }
            else if (spawnPrefabOnStart && inventoryPanelPrefab != null)
            {
                InitializePrefabApproach();
            }
        }

        void Update()
        {
            HandleInput();
        }

        /// <summary>
        /// 初始化预制件方式
        /// </summary>
        private void InitializePrefabApproach()
        {
            if (inventoryPanelPrefab == null)
            {
                Debug.LogError("请先设置背包面板预制件!");
                return;
            }
            
            // 实例化预制件
            spawnedPanel = Instantiate(inventoryPanelPrefab);
            spawnedPanel.name = "InventoryPanel_Demo";
            
            // 获取组件引用
            panelComponent = spawnedPanel.GetComponent<InventoryPanel>();
            if (panelComponent == null)
            {
                Debug.LogError("预制件上没有找到InventoryPanel组件!");
                return;
            }
            
            // 初始隐藏
            spawnedPanel.SetActive(false);
            
            Debug.Log("预制件方式初始化完成");
        }

        /// <summary>
        /// 初始化脚本方式
        /// </summary>
        private void InitializeScriptApproach()
        {
            scriptInventory = new InventorySystem();
            
            // 添加一些初始物品
            AddInitialItems();
            
            Debug.Log("脚本方式初始化完成");
            Debug.Log(scriptInventory.GetInventoryStatus());
        }

        /// <summary>
        /// 处理输入
        /// </summary>
        private void HandleInput()
        {
            if (Input.GetKeyDown(toggleKey))
            {
                ToggleInventory();
            }
            
            if (Input.GetKeyDown(addItemKey))
            {
                AddRandomItem();
            }
            
            if (Input.GetKeyDown(removeItemKey))
            {
                RemoveLastItem();
            }
        }

        /// <summary>
        /// 切换背包显示
        /// </summary>
        private void ToggleInventory()
        {
            if (useScriptApproach)
            {
                // 脚本方式：控制台显示
                Debug.Log("=== 当前背包状态 ===");
                Debug.Log(scriptInventory.GetInventoryStatus());
            }
            else if (spawnedPanel != null)
            {
                // 预制件方式：UI显示
                spawnedPanel.SetActive(!spawnedPanel.activeSelf);
                Debug.Log(spawnedPanel.activeSelf ? "背包已打开" : "背包已关闭");
            }
        }

        /// <summary>
        /// 添加随机物品
        /// </summary>
        private void AddRandomItem()
        {
            if (useScriptApproach)
            {
                AddRandomItemToScriptInventory();
            }
            else if (panelComponent != null)
            {
                panelComponent.AddRandomItem();
            }
        }

        /// <summary>
        /// 移除最后一个物品
        /// </summary>
        private void RemoveLastItem()
        {
            if (useScriptApproach)
            {
                RemoveLastItemFromScriptInventory();
            }
            else if (panelComponent != null)
            {
                // 通过面板组件移除
                var inventory = panelComponent.GetInventorySystem();
                var allItems = inventory.GetAllItems();
                if (allItems.Count > 0)
                {
                    var lastItem = allItems[allItems.Count - 1];
                    inventory.RemoveItem(lastItem);
                    Debug.Log($"移除了: {lastItem.Name}");
                }
            }
        }

        /// <summary>
        /// 为脚本方式添加随机物品
        /// </summary>
        private void AddRandomItemToScriptInventory()
        {
            if (scriptInventory == null) return;

            BaseItem randomItem = CreateRandomItem();
            if (randomItem != null)
            {
                scriptInventory.AddItem(randomItem);
                Debug.Log($"添加了随机物品: {randomItem.GetInfo()}");
                Debug.Log($"当前物品总数: {scriptInventory.GetTotalCount()}");
            }
        }

        /// <summary>
        /// 从脚本方式移除最后一个物品
        /// </summary>
        private void RemoveLastItemFromScriptInventory()
        {
            if (scriptInventory == null) return;

            var allItems = scriptInventory.GetAllItems();
            if (allItems.Count > 0)
            {
                var lastItem = allItems[allItems.Count - 1];
                scriptInventory.RemoveItem(lastItem);
                Debug.Log($"移除了: {lastItem.Name}");
                Debug.Log($"剩余物品数: {scriptInventory.GetTotalCount()}");
            }
            else
            {
                Debug.Log("背包为空，无法移除物品");
            }
        }

        /// <summary>
        /// 创建随机物品
        /// </summary>
        private BaseItem CreateRandomItem()
        {
            int itemType = Random.Range(0, 3);
            string itemName = $"物品_{Random.Range(1000, 9999)}";
            
            switch (itemType)
            {
                case 0:
                    return new WeaponItem(
                        $"{itemName}_武器",
                        Random.Range(5, 30),
                        Random.Range(50, 200)
                    );
                    
                case 1:
                    return new ArmorItem(
                        $"{itemName}_防具", 
                        Random.Range(5, 25),
                        Random.Range(2.0f, 15.0f)
                    );
                    
                case 2:
                    return new ConsumableItem(
                        $"{itemName}_消耗品",
                        Random.Range(10, 100),
                        Random.Range(5, 20)
                    );
                    
                default:
                    return null;
            }
        }

        /// <summary>
        /// 添加初始物品
        /// </summary>
        private void AddInitialItems()
        {
            if (scriptInventory == null) return;

            // 添加一些示例物品
            scriptInventory.AddItem(new WeaponItem("新手剑", 10, 100, "初始武器"));
            scriptInventory.AddItem(new ArmorItem("皮甲", 8, 5.0f, "基础防具"));
            scriptInventory.AddItem(new ConsumableItem("小药水", 30, 10, "恢复生命值"));
            
            Debug.Log("已添加初始物品");
        }

        /// <summary>
        /// 演示搜索功能
        /// </summary>
        public void DemoSearchFunction(string searchTerm, bool searchByName = true)
        {
            if (useScriptApproach && scriptInventory != null)
            {
                var results = searchByName ? 
                    scriptInventory.SearchByName(searchTerm) : 
                    scriptInventory.SearchByType(searchTerm);
                
                Debug.Log($"搜索 '{searchTerm}' 找到 {results.Count} 个结果:");
                foreach (var item in results)
                {
                    Debug.Log($"  {item.GetInfo()}");
                }
            }
        }

        /// <summary>
        /// 演示统计功能
        /// </summary>
        public void DemoStatistics()
        {
            if (useScriptApproach && scriptInventory != null)
            {
                Debug.Log("=== 背包统计 ===");
                Debug.Log($"总物品数: {scriptInventory.GetTotalCount()}");
                
                var typeCounts = scriptInventory.GetAllTypeCounts();
                foreach (var count in typeCounts)
                {
                    Debug.Log($"{count.Key}: {count.Value} 个");
                }
            }
        }

        /// <summary>
        /// 在编辑器中测试
        /// </summary>
        [ContextMenu("测试预制件方式")]
        private void TestPrefabApproach()
        {
            useScriptApproach = false;
            InitializePrefabApproach();
            Debug.Log("切换到预制件方式测试");
        }

        [ContextMenu("测试脚本方式")]
        private void TestScriptApproach()
        {
            useScriptApproach = true;
            InitializeScriptApproach();
            Debug.Log("切换到脚本方式测试");
        }

        [ContextMenu("添加10个随机物品")]
        private void AddTenRandomItems()
        {
            for (int i = 0; i < 10; i++)
            {
                AddRandomItem();
            }
        }

        [ContextMenu("清空背包")]
        private void ClearInventoryDemo()
        {
            if (useScriptApproach && scriptInventory != null)
            {
                scriptInventory.Clear();
                Debug.Log("背包已清空");
            }
            else if (panelComponent != null)
            {
                panelComponent.ClearInventory();
            }
        }

        /// <summary>
        /// 获取当前背包状态（用于UI显示或其他系统）
        /// </summary>
        public string GetCurrentInventoryStatus()
        {
            if (useScriptApproach && scriptInventory != null)
            {
                return scriptInventory.GetInventoryStatus();
            }
            else if (panelComponent != null)
            {
                return panelComponent.GetInventorySystem().GetInventoryStatus();
            }
            return "背包系统未初始化";
        }

        /// <summary>
        /// 外部添加物品接口
        /// </summary>
        public void AddItemFromExternal(BaseItem item)
        {
            if (useScriptApproach && scriptInventory != null)
            {
                scriptInventory.AddItem(item);
            }
            else if (panelComponent != null)
            {
                panelComponent.AddItemToInventory(item);
            }
        }
    }
}