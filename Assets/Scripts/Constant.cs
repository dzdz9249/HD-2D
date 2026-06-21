public static class Constant
{
    #region 人物动画相关

    public const string IsMovingParam = "isMoving";
    public const string MoveXParam = "moveX";
    public const string MoveYParam = "moveY";

    #endregion

    #region 人物重力相关

    public const float Gravity = -25f;
    public const float GroundSnapForce = -2f;
    public const float MaxVelocity = -40f;

    #endregion
    
    #region 队伍相关配置
    
    public const float PlayerSpeed = 5f;
    public const float FollowerDistance = 1f;
    public const float FollowSpeed = 5f;
    //队伍中每个成员之间的偏移
    public const float PartyMemberZOffset = 0.05f;
    //玩家每隔多少距离记录一次位置
    public const float NeedRecordMaxDistance = 0.05f;
    //需要记录玩家位置的最大数量
    public const int NeedRecordTrailCount = 100;

    #endregion

    #region 背包相关

    public const string StealPopupMessage = "是否要偷取该物品?";
    public const string ShopBuyPopupMessage = "是否要购买该物品?";
    
    #endregion
  
}