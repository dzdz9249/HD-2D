using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Logic.Character.MScriptableObject
{  
    [CreateAssetMenu(menuName = "MyGame/Setting/ProfessionBindEquipSO")]
    public class ProfessionBindEquipSO : ScriptableObject
    {
        public List<ProfessionEquipPair> list;
    }
    
    [System.Serializable]
    public struct ProfessionEquipPair
    {
        public CharacterProfession Profession;  
        public WeaponType weaponType; 
    }

}