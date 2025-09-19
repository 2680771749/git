# 无限容量背包系统

## 概述
这是一个面向对象的无限容量背包系统，使用C#实现，专为Unity游戏开发设计。系统支持存储任意类型的物品，并提供完整的CRUD操作和统计功能。

## 核心特性

### 1. 无限容量存储
- 使用 `Dictionary<string, List<object>>` 作为核心存储结构
- 按物品类型自动分类管理
- 支持任意数量的物品添加

### 2. 完整的物品管理
- **添加物品**: 泛型方法 `AddItem<T>()` 支持任意数据类型
- **查询功能**: 
  - `SearchByName()` - 按名称搜索
  - `SearchByType()` - 按类型搜索
- **移除功能**: 
  - `RemoveItem(item)` - 精确移除指定物品实例
  - `RemoveItem(name, type)` - 按名称和类型移除
- **统计功能**:
  - `GetTotalCount()` - 获取物品总数
  - `GetTypeCount()` - 获取指定类型数量
  - `GetAllTypeCounts()` - 获取所有类型统计

### 3. 类型安全与异常处理
- 严格的空值检查
- 参数验证和异常抛出
- 安全的类型转换

### 4. 扩展性
- 基类 `BaseItem` 提供基础功能
- 支持自定义物品类继承扩展
- 易于集成新的物品类型

## 类结构

### 核心类
1. **BaseItem** - 物品基类
   - 属性: Name, ItemType, Description
   - 方法: GetInfo()

2. **具体物品类** (继承自BaseItem)
   - WeaponItem - 武器类 (攻击力, 耐久度)
   - ArmorItem - 防具类 (防御力, 重量)
   - ConsumableItem - 消耗品类 (恢复值, 堆叠数量)

3. **InventorySystem** - 背包系统主类
   - 核心存储管理
   - 所有业务逻辑实现

### 辅助类
1. **InventoryTest** - 功能测试类
2. **InventoryUIController** - UI控制器

## 使用方法

### 基本操作
```csharp
// 创建背包实例
var inventory = new InventorySystem();

// 添加物品
var sword = new WeaponItem("青铜剑", 15, 100);
inventory.AddItem(sword);

// 查询物品
var weapons = inventory.SearchByType("Weapon");

// 移除物品
inventory.RemoveItem("青铜剑", "Weapon");

// 获取统计
int total = inventory.GetTotalCount();
```

### Unity集成
1. 将 `InventoryUIController` 脚本附加到GameObject
2. 在Inspector中配置UI组件引用
3. 运行场景测试功能

## 异常处理
系统包含完整的异常处理机制：
- `ArgumentNullException` - 空参数检查
- `ArgumentException` - 无效参数检查
- 安全的空值处理

## 性能考虑
- 使用字典提供O(1)的类型访问
- 列表操作提供高效的物品管理
- 避免不必要的内存分配

## 扩展指南

### 添加新物品类型
1. 创建新类继承 `BaseItem`
2. 添加特定属性和方法
3. 在 `InventorySystem` 中自动支持

### 自定义查询逻辑
重写 `SearchByName` 或 `SearchByType` 方法实现自定义搜索算法

## 测试覆盖
系统包含完整的单元测试：
- 物品添加和移除
- 查询功能验证
- 异常处理测试
- 统计功能验证

## 版本要求
- Unity 2019.4+
- .NET 4.x
- C# 7.3+

## 许可证
MIT License - 可自由使用和修改