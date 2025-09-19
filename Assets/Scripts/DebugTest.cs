using UnityEngine;
using SurvivalEvolution.Core;

namespace SurvivalEvolution
{
    /// <summary>
    /// 简单的调试测试
    /// </summary>
    public class DebugTest : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log("=== 开始调试测试 ===");
            
            // 测试基础物品功能
            TestBaseItem();
            TestInventorySystem();
            
            Debug.Log("=== 调试测试完成 ===");
        }

        private void TestBaseItem()
        {
            try
            {
                var weapon = new WeaponItem("测试剑", 10, 100);
                Debug.Log($"武器创建成功: {weapon.GetInfo()}");
                
                var armor = new ArmorItem("测试甲", 5, 2.5f);
                Debug.Log($"防具创建成功: {armor.GetInfo()}");
                
                var potion = new ConsumableItem("测试药水", 20);
                Debug.Log($"消耗品创建成功: {potion.GetInfo()}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"物品创建失败: {e.Message}");
            }
        }

        private void TestInventorySystem()
        {
            try
            {
                var inventory = new InventorySystem();
                
                // 添加物品
                inventory.AddItem(new WeaponItem("青铜剑", 15, 100));
                inventory.AddItem(new ArmorItem("皮甲", 10, 5.0f));
                inventory.AddItem(new ConsumableItem("治疗药水", 50));
                
                Debug.Log($"背包总物品数: {inventory.GetTotalCount()}");
                Debug.Log($"武器数量: {inventory.GetTypeCount("Weapon")}");
                
                // 测试搜索
                var weapons = inventory.SearchByType("Weapon");
                Debug.Log($"找到 {weapons.Count} 个武器");
                
                Debug.Log("背包系统测试成功");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"背包系统测试失败: {e.Message}");
            }
        }
    }
}