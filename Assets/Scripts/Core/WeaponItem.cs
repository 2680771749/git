namespace SurvivalEvolution.Core
{
    /// <summary>
    /// 武器物品类
    /// </summary>
    public class WeaponItem : BaseItem
    {
        /// <summary>
        /// 武器攻击力
        /// </summary>
        public int AttackPower { get; private set; }

        /// <summary>
        /// 武器耐久度
        /// </summary>
        public int Durability { get; private set; }

        /// <summary>
        /// 初始化武器物品
        /// </summary>
        /// <param name="name">武器名称</param>
        /// <param name="attackPower">攻击力</param>
        /// <param name="durability">耐久度</param>
        /// <param name="description">武器描述</param>
        public WeaponItem(string name, int attackPower, int durability, string description = "")
            : base(name, "Weapon", description)
        {
            AttackPower = attackPower;
            Durability = durability;
        }

        /// <summary>
        /// 获取武器详细信息
        /// </summary>
        /// <returns>武器信息字符串</returns>
        public override string GetInfo()
        {
            return base.GetInfo() + $", 攻击力: {AttackPower}, 耐久度: {Durability}";
        }
    }
}