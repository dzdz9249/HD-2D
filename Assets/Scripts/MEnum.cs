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

public enum BattleLayoutFormation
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
    Prepare
}