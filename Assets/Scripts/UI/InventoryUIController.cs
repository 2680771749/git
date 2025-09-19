using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using SurvivalEvolution.Core;

namespace SurvivalEvolution.Inventory
{
    /// <summary>
    /// 背包UI控制器
    /// </summary>
    public class InventoryUIController : MonoBehaviour
    {
        [Header("UI组件")]
        public Text inventoryText;
        public InputField searchInput;
        public Dropdown searchTypeDropdown;
        public Button searchButton;
        public Button addTestItemsButton;
        public Button clearButton;

        private InventorySystem _inventory;

        private void Start()
        {
            _inventory = new InventorySystem();
            SetupUI();
            AddTestItems(); // 初始添加一些测试物品
            UpdateInventoryDisplay();
        }

        private void SetupUI()
        {
            // 初始化搜索类型下拉框
            searchTypeDropdown.ClearOptions();
            searchTypeDropdown.options = new List<Dropdown.OptionData>
            {
                new Dropdown.OptionData("按名称"),
                new Dropdown.OptionData("按类型")
            };

            // 绑定按钮事件
            searchButton.onClick.AddListener(OnSearchClicked);
            addTestItemsButton.onClick.AddListener(AddTestItems);
            clearButton.onClick.AddListener(ClearInventory);
        }

        /// <summary>
        /// 添加测试物品
        /// </summary>
        public void AddTestItems()
        {
            // 清空当前背包
            _inventory.Clear();

            // 添加各种测试物品
            _inventory.AddItem(new WeaponItem("青铜剑", 15, 100, "新手武器"));
            _inventory.AddItem(new WeaponItem("铁斧", 20, 80, "砍树利器"));
            _inventory.AddItem(new ArmorItem("皮甲", 10, 5.0f, "轻便的皮甲"));
            _inventory.AddItem(new ArmorItem("铁盔", 8, 3.5f, "保护头部的铁盔"));
            _inventory.AddItem(new ConsumableItem("治疗药水", 50, 10, "恢复生命值"));
            _inventory.AddItem(new ConsumableItem("魔力药水", 0, 8, "恢复魔法值"));
            _inventory.AddItem(new WeaponItem("长弓", 12, 90, "远程武器"));

            UpdateInventoryDisplay();
            Debug.Log("已添加测试物品");
        }

        /// <summary>
        /// 处理搜索点击事件
        /// </summary>
        private void OnSearchClicked()
        {
            string searchText = searchInput.text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                UpdateInventoryDisplay();
                return;
            }

            List<BaseItem> results;
            if (searchTypeDropdown.value == 0) // 按名称搜索
            {
                results = _inventory.SearchByName(searchText);
            }
            else // 按类型搜索
            {
                results = _inventory.SearchByType(searchText);
            }

            DisplaySearchResults(results, searchText);
        }

        /// <summary>
        /// 显示搜索结果
        /// </summary>
        private void DisplaySearchResults(List<BaseItem> results, string searchTerm)
        {
            var sb = new StringBuilder();
            if (results.Count == 0)
            {
                sb.AppendLine($"未找到匹配 '{searchTerm}' 的物品");
            }
            else
            {
                sb.AppendLine($"找到 {results.Count} 个匹配 '{searchTerm}' 的物品:");
                sb.AppendLine("====================");
                
                foreach (var item in results)
                {
                    sb.AppendLine(item.GetInfo());
                }
            }

            inventoryText.text = sb.ToString();
        }

        /// <summary>
        /// 更新背包显示
        /// </summary>
        private void UpdateInventoryDisplay()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== 背包内容 ===");
            sb.AppendLine($"总物品数: {_inventory.GetTotalCount()}");
            sb.AppendLine("====================");

            var allItems = _inventory.GetAllItems();
            if (allItems.Count == 0)
            {
                sb.AppendLine("背包为空");
            }
            else
            {
                // 按类型分组显示
                var itemsByType = new Dictionary<string, List<BaseItem>>();
                foreach (var item in allItems)
                {
                    if (!itemsByType.ContainsKey(item.ItemType))
                    {
                        itemsByType[item.ItemType] = new List<BaseItem>();
                    }
                    itemsByType[item.ItemType].Add(item);
                }

                foreach (var typeGroup in itemsByType)
                {
                    sb.AppendLine($"[{typeGroup.Key}] - {typeGroup.Value.Count} 个物品:");
                    foreach (var item in typeGroup.Value)
                    {
                        sb.AppendLine($"  {item.GetInfo()}");
                    }
                    sb.AppendLine();
                }
            }

            inventoryText.text = sb.ToString();
        }

        /// <summary>
        /// 清空背包
        /// </summary>
        private void ClearInventory()
        {
            _inventory.Clear();
            UpdateInventoryDisplay();
            Debug.Log("背包已清空");
        }

        /// <summary>
        /// 添加自定义物品（示例方法）
        /// </summary>
        public void AddCustomItem(string name, string type, string description = "")
        {
            BaseItem newItem;
            switch (type.ToLower())
            {
                case "weapon":
                    newItem = new WeaponItem(name, UnityEngine.Random.Range(10, 30), 
                        UnityEngine.Random.Range(50, 150), description);
                    break;
                case "armor":
                    newItem = new ArmorItem(name, UnityEngine.Random.Range(5, 25), 
                        UnityEngine.Random.Range(2.0f, 10.0f), description);
                    break;
                case "consumable":
                    newItem = new ConsumableItem(name, UnityEngine.Random.Range(20, 100), 
                        UnityEngine.Random.Range(5, 20), description);
                    break;
                default:
                    Debug.LogWarning($"未知的物品类型: {type}");
                    return;
            }

            _inventory.AddItem(newItem);
            UpdateInventoryDisplay();
            Debug.Log($"已添加物品: {newItem.GetInfo()}");
        }

        /// <summary>
        /// 移除指定物品（示例方法）
        /// </summary>
        public void RemoveItem(string name, string type)
        {
            bool success = _inventory.RemoveItem(name, type);
            if (success)
            {
                Debug.Log($"已移除物品: {name} ({type})");
                UpdateInventoryDisplay();
            }
            else
            {
                Debug.LogWarning($"移除失败: 未找到 {name} ({type})");
            }
        }

        /// <summary>
        /// 获取背包统计信息
        /// </summary>
        public string GetInventoryStats()
        {
            return _inventory.GetInventoryStatus();
        }

        /// <summary>
        /// 在编辑器中快速测试
        /// </summary>
        [ContextMenu("测试背包功能")]
        private void TestInventoryFunctionality()
        {
            Debug.Log("=== 测试背包功能 ===");
            Debug.Log(GetInventoryStats());
            
            // 测试搜索
            var weapons = _inventory.SearchByType("Weapon");
            Debug.Log($"找到 {weapons.Count} 个武器");

            // 测试移除
            if (weapons.Count > 0)
            {
                RemoveItem(weapons[0].Name, weapons[0].ItemType);
            }
        }
    }
}