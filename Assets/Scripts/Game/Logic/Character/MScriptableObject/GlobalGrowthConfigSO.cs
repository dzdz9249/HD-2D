using UnityEngine;

namespace Game.Logic.Character.MScriptableObject
{
    [CreateAssetMenu(menuName = "MyGame/Growth/GrowthConfig")]
    public class GlobalGrowthConfigSO : ScriptableObject
    {
        public AnimationCurve RankS =  AnimationCurve.Linear(0, 0, 99, 4f);
        public AnimationCurve RankA =  AnimationCurve.Linear(0, 0, 99, 3.5f);
        public AnimationCurve RankB =  AnimationCurve.Linear(0, 0, 99, 3f);
        public AnimationCurve RankC =  AnimationCurve.Linear(0, 0, 99, 2.5f);
        public AnimationCurve RankD =  AnimationCurve.Linear(0, 0, 99, 2f);

        public AnimationCurve GetCurveByRank(GrowthRank  rank)
        {
            return rank switch
            {
                GrowthRank.S => RankS,
                GrowthRank.A => RankA,
                GrowthRank.B => RankB,
                GrowthRank.C => RankC,
                GrowthRank.D => RankD,
                _ => RankB
            };
        }
    }
}