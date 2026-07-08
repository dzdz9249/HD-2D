using System;

public enum UIType
{
    //关闭其他全屏和非全屏ui.并且允许其他非全屏ui创建后和他同时存在
    FullScreen,
    //允许其他非全屏ui同时存在。全屏ui进入时关闭
    UnFullScreen,
    //遮罩只允许自己存在并且禁止其他ui的操作
    Modal
}

public enum GameModeEnum
{
    Explore,
    InteractionMenu,
    Battle,
    Pause
}

public enum ActiveMap
{
    Player,
    UI,
    Battle,
    None
}

public enum CameraView
{
    Follow,
    Battle
}

//角色职业
[Serializable]
public enum CharacterProfession
{
    Any,
    Saber,
    Lancer,
    Archer,
    Rider ,
    Caster ,
    Berserker,
    Assassin 
}

public enum GrowthRank
{
    S,
    A,
    B,
    C,
    D,
}

public enum ItemType
{
    All,
    Equipment,
    Consumable,
}

public enum ItemCommonIconKey
{
    Weapon,      //武器类物品
    Armor,       //防具类物品
    Accessory,   //饰品类物品
    Healing,     //治疗类物品
    SP,          //sp恢复类物品
    Revive,      //复活类物品
    Cure,        //解除异常状态类物品
    KeyItem      //关键/任务道具类物品
}

public enum ShopAction
{
    None,
    Buy,
    Sell,
}

public enum SwapType
{
    Steal,
    Shop
}

[Serializable]
public enum WeaponType
{
    Sword,   //剑
    Spear,   //枪
    Dagger,  //匕首
    Axe,     //斧头
    Bow,     //弓
    Staff,   //杖 
}

public enum EquipmentType
{
    Weapon,
    Shield,
    Head,
    Body,
    Accessory,
}

public enum EquipmentSlotType
{
    Sword,
    Spear,
    Dagger,
    Axe,
    Bow,
    Staff,
    Shield,
    Head,
    Body,
    Accessory1,
    Accessory2
}

public enum PropertyType
{
    Hp,
    Sp,
    Spd,
    PAtk,
    PDef,
    MAtk,
    MDef,
    Accuracy,
    Evasion
}

public enum TransitionType
{
    None,
    Default,
    Wipe
}

public enum EnemyLayoutFormation
{
    Line,
    BossTriangle
}

public enum BattleSide
{
    Player,
    Enemy
}

public enum BattleRow
{
    Front,
    Back
}

public enum BattleState
{
    Prepare,      // 战斗准备阶段（加载资源、初始化阵型）
    RoundStart,   // 回合开始（检查存活单位、显示回合UI）
    PlayerTurn,   // 玩家操作阶段（选择攻击目标、使用技能道具）
    EnemyTurn,    // 敌人行动阶段（AI决策、执行动作）
    ExecuteAction,// 执行动作阶段（播放攻击动画、计算伤害）
    ActionResult, // 动作结算阶段（显示伤害数字、更新血量）
    RoundEnd,     // 回合结束（检查战斗结果、处理buff）
    Victory,      // 战斗胜利
    Defeat,       // 战斗失败
    End           // 战斗结束（释放资源、返回地图）
}

/// <summary>
/// 一天中的时段划分（24小时制分段）<br/>
/// 默认区间可在 TimeConfigSO.DayPhaseRanges 中调整。
/// </summary>
public enum TimeOfDay
{
    Dawn,         // 黎明 (5-7)
    Morning,      // 上午 (7-12)
    Noon,         // 正午 (12-13)
    Afternoon,    // 下午 (13-17)
    Evening,      // 傍晚 (17-19)
    Night,        // 夜晚 (19-5)
}

/// <summary>
/// 计划事件触发后是否需要重复触发。
/// </summary>
public enum ScheduledEventRepeatMode
{
    Once,         // 仅触发一次
    Daily,        // 每天同一时刻触发
    Weekly,       // 每周同一时刻触发
    Monthly,      // 每月同一日同时刻触发
    Yearly,       // 每年同一月日同时刻触发
}