using Game.Logic.Character.MScriptableObject;
using Game.MFramework.Singleton;
using UnityEngine;

namespace Game
{
    public class GameSetting : SingletonMono<GameSetting>
    {
        public ProfessionBindEquipSO ProfessionBindEquipSo;
        
        public WeaponType GetEquipTypeByProfession(CharacterProfession profession)
        {
            foreach (var item in  ProfessionBindEquipSo.list)
            {
                if (item.Profession == profession)
                {
                    return item.weaponType;
                }
            }

            return default;
        }

        public WeaponTypeIconSO WeaponTypeIconSo;

        public WeaponTypeData GetWeaponTypeData(WeaponType weaponType)
        {
            foreach (var data in  WeaponTypeIconSo.WeaponDataList)
            {
                if (data.WeaponType == weaponType)
                {
                    return data;
                }
            }
            return default;
        }
    }
}