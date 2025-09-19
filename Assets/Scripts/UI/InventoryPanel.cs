using UnityEngine;
using UnityEngine.UI;
using SurvivalEvolution.Core;

namespace SurvivalEvolution.Inventory
{
    /// <summary>
    /// 背包面板UI组件 - 预制件核心脚本
    /// 这个脚本专门为预制件设计，提供简单的拖拽式集成
    /// </summary>
    public class InventoryPanel : MonoBehaviour
    {
        [Header("UI组件引用")]
        [Tooltip("显示背包内容的文本组件")]
        public Text inventoryText;
        
        [Tooltip("搜索输入框")]
        public InputField searchInputField;
        
        [Tooltip("搜索类型下拉框")]
        public Dropdown searchTypeDropdown;
        
        [Header("功能按钮")]
        public Button searchButton;
        public Button addRandomItemButton;
        public Button clearInventoryButton;
        public Button closeButton;

        [Header("设置")]
        [Tooltip("是否在启动时自动添加测试物品")]
        public bool addTestItemsOnStart = true;
        
        [Tooltip("是否在启用时刷新显示")]
        public bool refreshOnEnable = true;

        // 背包系统实例
        private InventorySystem _inventory;

        private void Awake()
        {
            // 初始化背包
            _inventory = new InventorySystem();
            
            // 设置下拉框选项
            SetupDropdown();
            
            // 绑定按钮事件
            SetupButtonEvents();
        }

        private void Start()
        {
            if (addTestItemsOnStart)
            {
                AddTestItems();
            }
            
            UpdateDisplay();
        }

        private void OnEnable()
        {
            if (refreshOnEnable)
            {
                UpdateDisplay();
            }
        }

        /// <summary>
        /// 设置下拉框选项
        /// </summary>
        private void SetupDropdown()
        {
            if (searchTypeDropdown != null)
            {
                searchTypeDropdown.ClearOptions();
                searchTypeDropdown.options.Add(new Dropdown.OptionData("按名称搜索"));
                searchTypeDropdown.options.Add(new Dropdown.OptionData("按类型搜索"));
                searchTypeDropdown.value = 0;
            }
        }

        /// <summary>
        /// 设置按钮事件
        /// </summary>
        private void SetupButtonEvents()
        {
            // 搜索按钮
            if (searchButton != null)
            {
                searchButton.onClick.AddListener(OnSearchButtonClick);
            }
            
            // 添加随机物品按钮
            if (addRandomItemButton != null)
            {
                addRandomItemButton.onClick.AddListener(AddRandomItem);
            }
            
            // 清空背包按钮
            if (clearInventoryButton != null)
            {
                clearInventoryButton.onClick.AddListener(ClearInventory);
            }
            
            // 关闭按钮
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(ClosePanel);
            }
        }

        /// <summary>
        /// 搜索按钮点击事件
        /// </summary>
        private void OnSearchButtonClick()
        {
            if (string.IsNullOrEmpty(searchInputField.text))
            {
                // 如果搜索框为空，显示所有物品
                UpdateDisplay();
                return;
            }

            string searchText = searchInputField.text.Trim();
            if (searchTypeDropdown.value == 0) // 按名称搜索
            {
                var results = _inventory.SearchByName(searchText);
                DisplaySearchResults(results, $"名称包含 '{searchText}' 的物品");
            }
            else // 按类型搜索
            {
                var results = _inventory.SearchByType(searchText);
                DisplaySearchResults(results, $"类型为 '{searchText}' 的物品");
            }
        }

        /// <summary>
        /// 显示搜索结果
        /// </summary>
        private void DisplaySearchResults(System.Collections.Generic.List<BaseItem> results, string title)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine($"=== {title} ===");
            sb.AppendLine($"找到 {results.Count} 个结果");
            sb.AppendLine("====================");

            if (results.Count == 0)
            {
                sb.AppendLine("没有找到匹配的物品");
            }
            else
            {
                foreach (var item in results)
                {
                    sb.AppendLine(item.GetInfo());
                }
            }

            inventoryText.text = sb.ToString();
        }

        /// <summary>
        /// 添加测试物品
        /// </summary>
        public void AddTestItems()
        {
            _inventory.AddItem(new WeaponItem("青铜剑", 15, 100, "新手武器"));
            _inventory.AddItem(new WeaponItem("铁斧", 20, 80, "砍树利器"));
            _inventory.AddItem(new ArmorItem("皮甲", 10, 5.0f, "轻便的皮甲"));
            _inventory.AddItem(new ConsumableItem("治疗药水", 50, 10, "恢复生命值"));
            
            UpdateDisplay();
            Debug.Log("已添加测试物品");
        }

        /// <summary>
        /// 添加随机物品
        /// </summary>
        public void AddRandomItem()
        {
            BaseItem randomItem = null;
            int randomType = Random.Range(0, 3);
            
            switch (randomType)
            {
                case 0:
                    randomItem = new WeaponItem(
                        $"随机武器_{Random.Range(1, 100)}",
                        Random.Range(5, 30),
                        Random.Range(50, 150)
                    );
                    break;
                case 1:
                    randomItem = new ArmorItem(
                        $"随机防具_{Random.Range(1, 100)}",
                        Random.Range(5, 25),
                        Random.Range(2.0f, 15.0f)
                    );
                    break;
                case 2:
                    randomItem = new ConsumableItem(
                        $"随机消耗品_{Random.Range(1, 100)}",
                        Random.Range(10, 100),
                        Random.Range(5, 20)
                    );
                    break;
            }

            if (randomItem != null)
            {
                _inventory.AddItem(randomItem);
                UpdateDisplay();
                Debug.Log($"添加了随机物品: {randomItem.Name}");
            }
        }

        /// <summary>
        /// 清空背包
        /// </summary>
        public void ClearInventory()
        {
            _inventory.Clear();
            UpdateDisplay();
            Debug.Log("背包已清空");
        }

        /// <summary>
        /// 关闭面板
        /// </summary>
        public void ClosePanel()
        {
            gameObject.SetActive(false);
        }

        /// <summary>
        /// 更新显示
        /// </summary>
        public void UpdateDisplay()
        {
            if (inventoryText != null)
            {
                inventoryText.text = _inventory.GetInventoryStatus();
            }
        }

        /// <summary>
        /// 添加物品到背包（外部调用）
        /// </summary>
        public void AddItemToInventory(BaseItem item)
        {
            if (item != null)
            {
                _inventory.AddItem(item);
                UpdateDisplay();
                Debug.Log($"添加到背包: {item.Name}");
            }
        }

        /// <summary>
        /// 从背包移除物品（外部调用）
        /// </summary>
        public bool RemoveItemFromInventory(string name, string type)
        {
            bool success = _inventory.RemoveItem(name, type);
            if (success)
            {
                UpdateDisplay();
                Debug.Log($"从背包移除: {name}");
            }
            return success;
        }

        /// <summary>
        /// 获取背包物品总数
        /// </summary>
        public int GetItemCount()
        {
            return _inventory.GetTotalCount();
        }

        /// <summary>
        /// 获取背包系统实例（高级用法）
        /// </summary>
        public InventorySystem GetInventorySystem()
        {
            return _inventory;
        }

        /// <summary>
        /// 在编辑器中测试
        /// </summary>
        [ContextMenu("测试背包功能")]
        private void TestInventory()
        {
            AddTestItems();
            UpdateDisplay();
        }

        /// <summary>
        /// 在编辑器中清空
        /// </summary>
        [ContextMenu("清空背包")]
        private void ClearInventoryEditor()
        {
            ClearInventory();
        }
    }
}