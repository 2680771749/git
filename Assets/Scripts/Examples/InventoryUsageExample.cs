using UnityEngine;
using SurvivalEvolution.Core;

namespace SurvivalEvolution.Examples
{
    /// <summary>
    /// 背包系统使用示例
    /// 演示如何在游戏中使用背包系统的各种功能
    /// </summary>
    public class InventoryUsageExample : MonoBehaviour
    {
        private InventorySystem _inventory;

        private void Start()
        {
            _inventory = new InventorySystem();
            DemonstrateUsage();
        }

        /// <summary>
        /// 演示背包系统的各种用法
        /// </summary>
        private void DemonstrateUsage()
        {
            Debug.Log("=== 背包系统使用示例 ===");

            // 1. 基本物品管理
            BasicItemManagement();

            // 2. 高级查询功能
            AdvancedSearching();

            // 3. 批量操作
            BatchOperations();

            // 4. 实际游戏场景应用
            GameScenarioExamples();
        }

        private void BasicItemManagement()
        {
            Debug.Log("\n--- 基本物品管理 ---");

            // 创建各种物品
            var rareSword = new WeaponItem("传说之剑", 45, 200, "传说中的神器");
            var epicArmor = new ArmorItem("龙鳞甲", 35, 12.0f, "用龙鳞打造的顶级护甲");
            var superPotion = new ConsumableItem("超级治疗药水", 150, 3, "瞬间恢复大量生命值");

            // 添加物品
            _inventory.AddItem(rareSword);
            _inventory.AddItem(epicArmor);
            _inventory.AddItem(superPotion);

            Debug.Log($"添加了3件稀有物品，当前总数: {_inventory.GetTotalCount()}");
        }

        private void AdvancedSearching()
        {
            Debug.Log("\n--- 高级搜索功能 ---");

            // 模糊搜索示例
            var allWeapons = _inventory.SearchByType("Weapon");
            Debug.Log($"找到 {allWeapons.Count} 件武器:");

            foreach (var weapon in allWeapons)
            {
                Debug.Log($"  {weapon.GetInfo()}");
            }

            // 精确名称搜索
            var specificItem = _inventory.SearchByName("传说之剑");
            if (specificItem.Count > 0)
            {
                Debug.Log($"找到特定物品: {specificItem[0].GetInfo()}");
            }
        }

        private void BatchOperations()
        {
            Debug.Log("\n--- 批量操作 ---");

            // 批量添加物品
            for (int i = 1; i <= 5; i++)
            {
                var item = new ConsumableItem($"小药水#{i}", 20, 10);
                _inventory.AddItem(item);
            }

            Debug.Log($"批量添加后总数: {_inventory.GetTotalCount()}");

            // 批量移除特定类型
            var potions = _inventory.SearchByType("Consumable");
            Debug.Log($"当前有 {potions.Count} 个消耗品");

            // 移除前两个消耗品
            if (potions.Count >= 2)
            {
                _inventory.RemoveItem(potions[0]);
                _inventory.RemoveItem(potions[1]);
                Debug.Log($"移除2个消耗品后总数: {_inventory.GetTotalCount()}");
            }
        }

        private void GameScenarioExamples()
        {
            Debug.Log("\n--- 游戏场景示例 ---");

            // 场景1: 玩家获得战利品
            SimulateLootDrop();

            // 场景2: 商店交易
            SimulateShopTransaction();

            // 场景3: 装备管理
            SimulateEquipmentManagement();
        }

        private void SimulateLootDrop()
        {
            Debug.Log("场景: 击败敌人获得战利品");

            // 模拟随机掉落
            var droppedItems = new BaseItem[]
            {
                new WeaponItem("生锈的短剑", 8, 60, "普通的战利品"),
                new ConsumableItem("小型治疗药水", 30, 10),
                new ArmorItem("皮手套", 5, 1.0f, "基本的防护")
            };

            foreach (var item in droppedItems)
            {
                _inventory.AddItem(item);
                Debug.Log($"获得: {item.GetInfo()}");
            }

            Debug.Log($"获得战利品后背包总数: {_inventory.GetTotalCount()}");
        }

        private void SimulateShopTransaction()
        {
            Debug.Log("场景: 商店购买物品");

            // 创建商店商品
            var shopItem = new WeaponItem("精钢长剑", 25, 120, "商店出售的优质武器");

            // 模拟购买（添加到背包）
            _inventory.AddItem(shopItem);
            Debug.Log($"购买商品: {shopItem.GetInfo()}");

            // 检查背包状态
            Debug.Log($"购买后武器数量: {_inventory.GetTypeCount("Weapon")}");
        }

        private void SimulateEquipmentManagement()
        {
            Debug.Log("场景: 装备管理");

            // 获取所有装备
            var equipment = _inventory.SearchByType("Weapon");
            equipment.AddRange(_inventory.SearchByType("Armor"));

            Debug.Log($"当前拥有 {equipment.Count} 件装备:");

            foreach (var item in equipment)
            {
                Debug.Log($"  {item.Name} - {item.ItemType}");
            }

            // 模拟装备最佳武器
            if (equipment.Count > 0)
            {
                var bestWeapon = equipment[0]; // 简单选择第一个
                Debug.Log($"装备: {bestWeapon.Name}");

                // 这里可以添加实际的装备逻辑
                // 比如: player.EquipWeapon(bestWeapon as WeaponItem);
            }
        }

        /// <summary>
        /// 获取背包统计信息（可用于UI显示）
        /// </summary>
        public string GetInventorySummary()
        {
            var summary = new System.Text.StringBuilder();
            summary.AppendLine("=== 背包统计 ===");
            summary.AppendLine($"总物品数: {_inventory.GetTotalCount()}");

            var typeCounts = _inventory.GetAllTypeCounts();
            foreach (var typeCount in typeCounts)
            {
                summary.AppendLine($"{typeCount.Key}: {typeCount.Value} 个");
            }

            return summary.ToString();
        }

        /// <summary>
        /// 清空背包（用于重置场景）
        /// </summary>
        public void ClearInventoryForNewGame()
        {
            _inventory.Clear();
            Debug.Log("背包已清空，准备新游戏");
        }

        /// <summary>
        /// 快速保存背包状态（示例）
        /// </summary>
        public void QuickSaveInventory()
        {
            Debug.Log("快速保存背包状态...");
            Debug.Log(GetInventorySummary());
            // 这里可以添加实际的保存逻辑
        }

        /// <summary>
        /// 在编辑器中测试
        /// </summary>
        [ContextMenu("运行使用示例")]
        private void RunExampleInEditor()
        {
            _inventory = new InventorySystem();
            DemonstrateUsage();
        }
    }
}