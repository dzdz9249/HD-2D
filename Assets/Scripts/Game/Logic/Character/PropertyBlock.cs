using System;

namespace Game.Logic.Character
{
    [Serializable]
    public struct PropertyBlock
    {
        public int MaxHP;       //最大生命值
        
        public int MaxSP;       //最大法力
        
        public int PAtk;        //物理攻击力
        
        public int PDef;        //物理防御力
        
        public int MAtk;        //魔法攻击力
        
        public int MDef;        //魔法防御力
       
        public int Speed;       //速度
       
        public int Accuracy;    //命中率
       
        public int Evasion;     //闪避率

        public static PropertyBlock Zero => new ();
        
        public static PropertyBlock operator +(PropertyBlock a,PropertyBlock b)
        {
            return new PropertyBlock()
            {
                MaxHP = a.MaxHP + b.MaxHP,
                MaxSP = a.MaxSP + b.MaxSP,
                PAtk = a.PAtk + b.PAtk,
                PDef = a.PDef + b.PDef,
                MAtk = a.MAtk + b.MAtk,
                MDef = a.MDef + b.MDef,
                Speed = a.Speed + b.Speed,
                Accuracy = a.Accuracy + b.Accuracy,
                Evasion = a.Evasion + b.Evasion,
            };
        }
    }
}