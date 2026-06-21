using UnityEngine;

namespace Game.Logic.Character.MScriptableObject
{
    [CreateAssetMenu(menuName = "MyGame/Characters/EnemyDefSO")]
    public class EnemyDefSO : CharacterDefSO,ICharacterPropertyProvider
    {
        public PropertyBlock GetPropertyBlock(int level)
        {
            return PropertyBlock;
        }
    }
}