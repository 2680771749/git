using UnityEngine;

namespace SurvivalEvolution.Core
{
    /// <summary>
    /// 简单的背包系统测试
    /// </summary>
    public class TestInventory : MonoBehaviour
    {
        private InventorySystem _inventory;

        private void Start()
        {
            _inventory = new InventorySystem();
            TestBasicFunctionality();
        }

        private void TestBasicFunctionality()
        {
            Debug.Log("=== 开始测试背包系统 ===");
            
            // 测试添加物品
            var sword = new WeaponItem("青铜剑", 15, 100);
            var armor = new ArmorItem("皮甲", 10, 5.0f);
            var potion = new ConsumableItem("治疗药水", 50, 10);
            
            _inventory.AddItem(sword);
            _inventory.AddItem(armor);
            _inventory.AddItem(potion);
            
            Debug.Log($"总物品数: {_inventory.GetTotalCount()}");
            Debug.Log($"武器数量: {_inventory.GetTypeCount("Weapon")}");
            Debug.Log($"防具数量: {_inventory.GetTypeCount("Armor")}");
            Debug.Log($"消耗品数量: {_inventory.GetTypeCount("Consumable")}");
            
            // 测试搜索功能
            var weapons = _inventory.SearchByType("Weapon");
            Debug.Log($"找到 {weapons.Count} 个武器");
            
            var swordSearch = _inventory.SearchByName("青铜剑");
            Debug.Log($"找到 {swordSearch.Count} 个青铜剑");
            
            // 测试移除功能
            bool removed = _inventory.RemoveItem(sword);
            Debug.Log($"移除青铜剑: {removed}");
            Debug.Log($"移除后总物品数: {_inventory.GetTotalCount()}");
            
            Debug.Log("=== 测试完成 ===");
        }
    }
}