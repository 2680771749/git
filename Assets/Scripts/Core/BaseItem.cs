using System;

namespace SurvivalEvolution.Core
{
    /// <summary>
    /// 物品基类，所有具体物品类的抽象基类
    /// </summary>
    public abstract class BaseItem
    {
        /// <summary>
        /// 物品名称
        /// </summary>
        public string Name { get; protected set; }

        /// <summary>
        /// 物品类型
        /// </summary>
        public string ItemType { get; protected set; }

        /// <summary>
        /// 物品描述
        /// </summary>
        public string Description { get; protected set; }

        /// <summary>
        /// 初始化物品基类
        /// </summary>
        /// <param name="name">物品名称</param>
        /// <param name="itemType">物品类型</param>
        /// <param name="description">物品描述</param>
        protected BaseItem(string name, string itemType, string description = "")
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            ItemType = itemType ?? throw new ArgumentNullException(nameof(itemType));
            Description = description ?? string.Empty;
        }

        /// <summary>
        /// 获取物品信息
        /// </summary>
        /// <returns>物品信息字符串</returns>
        public virtual string GetInfo()
        {
            return $"名称: {Name}, 类型: {ItemType}, 描述: {Description}";
        }
    }
}