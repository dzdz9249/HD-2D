using System;
using UnityEngine;

namespace Game.Logic.Character.MScriptableObject
{
    [CreateAssetMenu(menuName = "MyGame/Characters/ProfessionDefSO")]
    public class ProfessionDefSO : CharacterDefSO,ICharacterPropertyProvider
    {
        [Header("职业")]
        public CharacterProfession  Profession;
        [Header("成长曲线配置")]
        public GlobalGrowthConfigSO GlobalGrowthConfig;

        public GrowthProfile GrowthProfile;

        public PropertyBlock GetPropertyBlock(int level)
        {
            float hpMult = GlobalGrowthConfig.GetCurveByRank(GrowthProfile.HP).Evaluate(level) + 1;
            float spMult = GlobalGrowthConfig.GetCurveByRank(GrowthProfile.SP).Evaluate(level) + 1;
            float pAtkMult = GlobalGrowthConfig.GetCurveByRank(GrowthProfile.PAtk).Evaluate(level) + 1;
            float pDefMult = GlobalGrowthConfig.GetCurveByRank(GrowthProfile.PDef).Evaluate(level) + 1;
            float mAtkMult = GlobalGrowthConfig.GetCurveByRank(GrowthProfile.MAtk).Evaluate(level) + 1;
            float mDefMult = GlobalGrowthConfig.GetCurveByRank(GrowthProfile.MDef).Evaluate(level) + 1;
            float speedMult = GlobalGrowthConfig.GetCurveByRank(GrowthProfile.Speed).Evaluate(level) + 1;

            return new PropertyBlock()
            {
                MaxHP = Mathf.RoundToInt(PropertyBlock.MaxHP * hpMult),
                MaxSP = Mathf.RoundToInt(PropertyBlock.MaxSP * spMult),
                PAtk = Mathf.RoundToInt(PropertyBlock.PAtk * pAtkMult),
                PDef = Mathf.RoundToInt(PropertyBlock.PDef * pDefMult),
                MAtk = Mathf.RoundToInt(PropertyBlock.MAtk * mAtkMult),
                MDef = Mathf.RoundToInt(PropertyBlock.MDef * mDefMult),
                Speed = Mathf.RoundToInt(PropertyBlock.Speed * speedMult),
                Accuracy = PropertyBlock.Accuracy,
                Evasion = PropertyBlock.Evasion,
            };
        }
        
    }

    [Serializable]
    public struct GrowthProfile
    {
        public GrowthRank HP;     
        
        public GrowthRank SP;     
        
        public GrowthRank PAtk;      
        
        public GrowthRank PDef;      
        
        public GrowthRank MAtk;      
        
        public GrowthRank MDef;      
       
        public GrowthRank Speed;     
       
        public GrowthRank Accuracy;  
       
        public GrowthRank Evasion;   
    }
}