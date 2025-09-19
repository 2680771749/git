using System;
using System.Linq;
using UnityEngine;
using SurvivalEvolution.Core;

namespace SurvivalEvolution.Tests
{
    /// <summary>
    /// 背包系统测试类
    /// </summary>
    public class InventoryTest : MonoBehaviour
    {
        private InventorySystem _inventory;

        private void Start()
        {
            _inventory = new InventorySystem();
            TestInventorySystem();
        }

        /// <summary>
        /// 测试背包系统所有功能
        /// </summary>
        private void TestInventorySystem()
        {
            Debug.Log("=== 开始测试背包系统 ===");

            // 测试1: 添加物品
            TestAddItems();

            // 测试2: 查询功能
            TestSearchFunctions();

            // 测试3: 移除功能
            TestRemoveFunctions();

            // 测试4: 统计功能
            TestStatistics();

            // 测试5: 异常处理
            TestErrorHandling();

            Debug.Log("=== 背包系统测试完成 ===");
        }

        private void TestAddItems()
        {
            Debug.Log("\n--- 测试添加物品 ---");

            // 创建各种类型的物品
            var sword = new WeaponItem("青铜剑", 15, 100, "一把锋利的青铜剑");
            var armor = new ArmorItem("铁甲", 25, 8.5f, "沉重的铁制盔甲");
            var potion = new ConsumableItem("治疗药水", 50, 5, "恢复生命值的药水");
            var bow = new WeaponItem("长弓", 12, 80, "远程攻击武器");

            // 添加物品到背包
            _inventory.AddItem(sword);
            _inventory.AddItem(armor);
            _inventory.AddItem(potion);
            _inventory.AddItem(bow);

            Debug.Log($"添加了4件物品，当前总数: {_inventory.GetTotalCount()}");
            Debug.Log(_inventory.GetInventoryStatus());
        }

        private void TestSearchFunctions()
        {
            Debug.Log("\n--- 测试查询功能 ---");

            // 按名称搜索
            var weapons = _inventory.SearchByName("青铜剑");
            Debug.Log($"按名称搜索'青铜剑': 找到 {weapons.Count} 个物品");
            foreach (var weapon in weapons)
            {
                Debug.Log(weapon.GetInfo());
            }

            // 按类型搜索
            var allWeapons = _inventory.SearchByType("Weapon");
            Debug.Log($"按类型搜索'Weapon': 找到 {allWeapons.Count} 个武器");
            foreach (var weapon in allWeapons)
            {
                Debug.Log(weapon.GetInfo());
            }
        }

        private void TestRemoveFunctions()
        {
            Debug.Log("\n--- 测试移除功能 ---");

            // 先获取要移除的物品
            var swordToRemove = _inventory.SearchByName("青铜剑").FirstOrDefault();
            if (swordToRemove != null)
            {
                bool removed = _inventory.RemoveItem(swordToRemove);
                Debug.Log($"移除青铜剑: {(removed ? "成功" : "失败")}");
            }

            // 使用名称和类型精确移除
            bool removedByDetails = _inventory.RemoveItem("长弓", "Weapon");
            Debug.Log($"按名称和类型移除长弓: {(removedByDetails ? "成功" : "失败")}");

            Debug.Log($"移除后物品总数: {_inventory.GetTotalCount()}");
            Debug.Log(_inventory.GetInventoryStatus());
        }

        private void TestStatistics()
        {
            Debug.Log("\n--- 测试统计功能 ---");

            Debug.Log($"背包物品总数: {_inventory.GetTotalCount()}");
            Debug.Log($"武器类型数量: {_inventory.GetTypeCount("Weapon")}");
            Debug.Log($"防具类型数量: {_inventory.GetTypeCount("Armor")}");

            var allCounts = _inventory.GetAllTypeCounts();
            foreach (var count in allCounts)
            {
                Debug.Log($"{count.Key}: {count.Value} 个");
            }
        }

        private void TestErrorHandling()
        {
            Debug.Log("\n--- 测试异常处理 ---");

            try
            {
                // 测试空物品
                _inventory.AddItem<WeaponItem>(null);
            }
            catch (ArgumentNullException ex)
            {
                Debug.Log($"空物品异常捕获: {ex.Message}");
            }

            try
            {
                // 测试空名称搜索
                _inventory.SearchByName("");
            }
            catch (ArgumentException ex)
            {
                Debug.Log($"空名称搜索异常捕获: {ex.Message}");
            }

            // 测试移除不存在的物品
            bool result = _inventory.RemoveItem("不存在的物品", "Weapon");
            Debug.Log($"移除不存在的物品: {(result ? "成功" : "失败")}");
        }

        /// <summary>
        /// 在Unity编辑器中快速测试
        /// </summary>
        [ContextMenu("快速测试背包系统")]
        private void QuickTest()
        {
            _inventory = new InventorySystem();
            TestInventorySystem();
        }
    }
}