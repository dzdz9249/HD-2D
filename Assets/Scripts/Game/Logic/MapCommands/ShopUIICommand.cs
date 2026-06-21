using System;
using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.Interactor;
using Game.Logic.Inventory;
using Game.Logic.Party;
using Game.Logic.UI.Events;
using Game.MFramework.Event;
using UnityEngine;

namespace Game.Logic.MapCommands
{
    public class ShopUICommand :MonoBehaviour, ICommandBase
    {
        [SerializeField] private CommandData _commandData; 
        public CommandData CommandData => _commandData;
        private InventoryData _inventoryData;
        private void Start()
        {
            CharacterIdentity characterIdentity =  GetComponent<CharacterIdentity>();
            string id = characterIdentity.CharacterDefSO.ID;
            CharacterRuntimeData npcRuntimeData = NpcManager.Instance.GetNpcRuntimeDataById(id);
            _inventoryData = npcRuntimeData.InventoryData;
        }

        public bool ExecuteCommand(object interactor)
        {
            EventBus.Push(new ShopUIRequestEvent(_inventoryData));
            return true;
        }
        
    }
}