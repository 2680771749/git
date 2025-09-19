using System;
using System.Collections.Generic;
using System.Linq;
using SurvivalEvolution.Core;

namespace SurvivalEvolution.Core
{
    /// <summary>
    /// 无限容量背包系统
    /// </summary>
    public class InventorySystem
    {
        /// <summary>
        /// 核心存储结构：按物品类型分类的字典
        /// </summary>
        private readonly Dictionary<string, List<object>> _items = new Dictionary<string, List<object>>();

        /// <summary>
        /// 添加物品到背包（泛型方法）
        /// </summary>
        /// <typeparam name="T">物品类型</typeparam>
        /// <param name="item">要添加的物品</param>
        /// <returns>是否添加成功</returns>
        /// <exception cref="ArgumentNullException">当物品为null时抛出</exception>
        public bool AddItem<T>(T item) where T : BaseItem
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item), "物品不能为null");
            }

            if (string.IsNullOrEmpty(item.ItemType))
            {
                throw new ArgumentException("物品类型不能为空", nameof(item.ItemType));
            }

            // 如果该类型不存在，创建新的列表
            if (!_items.ContainsKey(item.ItemType))
            {
                _items[item.ItemType] = new List<object>();
            }

            _items[item.ItemType].Add(item);
            return true;
        }

        /// <summary>
        /// 根据名称搜索物品
        /// </summary>
        /// <param name="name">物品名称</param>
        /// <param name="comparison">字符串比较方式（默认不区分大小写）</param>
        /// <returns>匹配的物品列表</returns>
        /// <exception cref="ArgumentException">当名称为空或null时抛出</exception>
        public List<BaseItem> SearchByName(string name, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("名称不能为空", nameof(name));
            }

            var result = new List<BaseItem>();
            foreach (var typeList in _items.Values)
            {
                foreach (var item in typeList.OfType<BaseItem>())
                {
                    if (item.Name.Equals(name, comparison))
                    {
                        result.Add(item);
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 根据类型搜索物品
        /// </summary>
        /// <param name="itemType">物品类型</param>
        /// <param name="comparison">字符串比较方式（默认不区分大小写）</param>
        /// <returns>匹配的物品列表</returns>
        /// <exception cref="ArgumentException">当类型为空或null时抛出</exception>
        public List<BaseItem> SearchByType(string itemType, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(itemType))
            {
                throw new ArgumentException("类型不能为空", nameof(itemType));
            }

            var result = new List<BaseItem>();
            foreach (var kvp in _items)
            {
                if (kvp.Key.Equals(itemType, comparison))
                {
                    result.AddRange(kvp.Value.OfType<BaseItem>());
                }
            }
            return result;
        }

        /// <summary>
        /// 移除指定物品
        /// </summary>
        /// <param name="item">要移除的物品</param>
        /// <returns>是否移除成功</returns>
        /// <exception cref="ArgumentNullException">当物品为null时抛出</exception>
        public bool RemoveItem(BaseItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item), "物品不能为null");
            }

            if (string.IsNullOrEmpty(item.ItemType))
            {
                return false;
            }

            if (_items.ContainsKey(item.ItemType))
            {
                var removed = _items[item.ItemType].Remove(item);
                // 如果该类型列表为空，移除类型键
                if (_items[item.ItemType].Count == 0)
                {
                    _items.Remove(item.ItemType);
                }
                return removed;
            }
            return false;
        }

        /// <summary>
        /// 根据名称和类型精确移除物品
        /// </summary>
        /// <param name="name">物品名称</param>
        /// <param name="itemType">物品类型</param>
        /// <param name="comparison">字符串比较方式（默认不区分大小写）</param>
        /// <returns>是否移除成功</returns>
        public bool RemoveItem(string name, string itemType, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(itemType))
            {
                return false;
            }

            if (_items.ContainsKey(itemType))
            {
                var itemToRemove = _items[itemType]
                    .OfType<BaseItem>()
                    .FirstOrDefault(item => 
                        item.Name.Equals(name, comparison) && 
                        item.ItemType.Equals(itemType, comparison));

                if (itemToRemove != null)
                {
                    return RemoveItem(itemToRemove);
                }
            }
            return false;
        }

        /// <summary>
        /// 获取背包中物品总数
        /// </summary>
        /// <returns>物品总数</returns>
        public int GetTotalCount()
        {
            return _items.Values.Sum(list => list.Count);
        }

        /// <summary>
        /// 获取指定类型的物品数量
        /// </summary>
        /// <param name="itemType">物品类型</param>
        /// <param name="comparison">字符串比较方式（默认不区分大小写）</param>
        /// <returns>该类型的物品数量</returns>
        public int GetTypeCount(string itemType, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(itemType))
            {
                return 0;
            }

            var matchingTypes = _items
                .Where(kvp => kvp.Key.Equals(itemType, comparison))
                .ToList();

            return matchingTypes.Sum(kvp => kvp.Value.Count);
        }

        /// <summary>
        /// 获取所有物品类型及其数量
        /// </summary>
        /// <returns>类型-数量的字典</returns>
        public Dictionary<string, int> GetAllTypeCounts()
        {
            return _items.ToDictionary(
                kvp => kvp.Key, 
                kvp => kvp.Value.Count);
        }

        /// <summary>
        /// 清空背包
        /// </summary>
        public void Clear()
        {
            _items.Clear();
        }

        /// <summary>
        /// 检查背包是否为空
        /// </summary>
        /// <returns>是否为空</returns>
        public bool IsEmpty()
        {
            return _items.Count == 0;
        }

        /// <summary>
        /// 获取背包中所有物品
        /// </summary>
        /// <returns>所有物品的列表</returns>
        public List<BaseItem> GetAllItems()
        {
            return _items.Values
                .SelectMany(list => list.OfType<BaseItem>())
                .ToList();
        }

        /// <summary>
        /// 获取背包状态信息
        /// </summary>
        /// <returns>背包状态字符串</returns>
        public string GetInventoryStatus()
        {
            var status = $"总物品数: {GetTotalCount()}\n";
            status += $"物品类型数: {_items.Count}\n";
            
            foreach (var kvp in _items)
            {
                status += $"{kvp.Key}: {kvp.Value.Count} 个物品\n";
            }

            return status;
        }
    }
}