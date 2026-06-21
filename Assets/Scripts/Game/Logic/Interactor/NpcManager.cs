using System.Collections.Generic;
using System.Linq;
using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using Game.MFramework.Singleton;

namespace Game.Logic.Interactor
{
    public class NpcManager : SingletonMono<NpcManager>
    {
        private List<CharacterRuntimeData> npcRuntimeData = new List<CharacterRuntimeData>();

        public void AddNpc(CharacterDefSO characterDefSo)
        {
            npcRuntimeData.Add(new CharacterRuntimeData(characterDefSo));
        }

        public void RemoveNpc(CharacterRuntimeData runtimeData)
        {
            npcRuntimeData.Remove(runtimeData);
        }

        public void RemoveNpcById(string id)
        {
            for (int i = 0; i < npcRuntimeData.Count; i++)
            {
                CharacterRuntimeData runtimeData =  npcRuntimeData[i];
                if (runtimeData.CharacterDef.ID == id)
                {
                    npcRuntimeData.RemoveAt(i);
                }
            }
        }

        public CharacterRuntimeData GetNpcRuntimeDataById(string id)
        {
            return npcRuntimeData.FirstOrDefault(runtimeData => runtimeData.CharacterDef.ID == id);
        }
    }
}