namespace SurvivalEvolution.Core
{
    /// <summary>
    /// 消耗品物品类
    /// </summary>
    public class ConsumableItem : BaseItem
    {
        /// <summary>
        /// 恢复值
        /// </summary>
        public int HealAmount { get; private set; }

        /// <summary>
        /// 堆叠数量
        /// </summary>
        public int StackCount { get; private set; }

        /// <summary>
        /// 最大堆叠数量
        /// </summary>
        public int MaxStack { get; private set; }

        /// <summary>
        /// 初始化消耗品物品
        /// </summary>
        /// <param name="name">消耗品名称</param>
        /// <param name="healAmount">恢复值</param>
        /// <param name="maxStack">最大堆叠数量</param>
        /// <param name="description">消耗品描述</param>
        public ConsumableItem(string name, int healAmount, int maxStack = 10, string description = "")
            : base(name, "Consumable", description)
        {
            HealAmount = healAmount;
            MaxStack = maxStack;
            StackCount = 1;
        }

        /// <summary>
        /// 增加堆叠数量
        /// </summary>
        /// <param name="amount">增加数量</param>
        /// <returns>是否成功增加</returns>
        public bool AddToStack(int amount = 1)
        {
            if (StackCount + amount <= MaxStack)
            {
                StackCount += amount;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取消耗品详细信息
        /// </summary>
        /// <returns>消耗品信息字符串</returns>
        public override string GetInfo()
        {
            return base.GetInfo() + $", 恢复值: {HealAmount}, 堆叠: {StackCount}/{MaxStack}";
        }
    }
}