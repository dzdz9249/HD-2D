using Game.Logic.Character.MScriptableObject;
using UnityEngine;

namespace Game.Logic.Character
{
    public class CharacterIdentity : MonoBehaviour
    {
        [SerializeField]private CharacterDefSO _characterDefSO;
        
        public CharacterDefSO CharacterDefSO => _characterDefSO;

        public void SetCharacterIdentity(CharacterDefSO  characterDefSO)
        {
            this._characterDefSO = _characterDefSO;
        }
    }
}