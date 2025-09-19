namespace SurvivalEvolution.Core
{
    /// <summary>
    /// 防具物品类
    /// </summary>
    public class ArmorItem : BaseItem
    {
        /// <summary>
        /// 防御力
        /// </summary>
        public int Defense { get; private set; }

        /// <summary>
        /// 重量
        /// </summary>
        public float Weight { get; private set; }

        /// <summary>
        /// 初始化防具物品
        /// </summary>
        /// <param name="name">防具名称</param>
        /// <param name="defense">防御力</param>
        /// <param name="weight">重量</param>
        /// <param name="description">防具描述</param>
        public ArmorItem(string name, int defense, float weight, string description = "")
            : base(name, "Armor", description)
        {
            Defense = defense;
            Weight = weight;
        }

        /// <summary>
        /// 获取防具详细信息
        /// </summary>
        /// <returns>防具信息字符串</returns>
        public override string GetInfo()
        {
            return base.GetInfo() + $", 防御力: {Defense}, 重量: {Weight}";
        }
    }
}