using Game.Logic.Character;
using Game.Logic.Interactor;
using Game.Logic.Inventory;
using Game.Logic.Party;
using Game.Logic.UI.Events;
using Game.MFramework.Event;
using UnityEngine;

namespace Game.Logic.MapCommands
{
    public class StealUICommand: MonoBehaviour,ICommandBase
    {
        [SerializeField] private CommandData _commandData; 
        public CommandData CommandData => _commandData;
      
        public StealCommand StealCommand { get; private set; }

        public InventoryData StolenInventory { get; private set; }
        private string _uiName = "StealPanel";
        //public List<ItemDefinitionSO> inventoryList;
        private void Awake()
        {
            StealCommand = new StealCommand();
        }

        private void Start()
        {
            CharacterIdentity characterIdentity =  GetComponent<CharacterIdentity>();
            string id = characterIdentity.CharacterDefSO.ID;
            CharacterRuntimeData npcRuntimeData = NpcManager.Instance.GetNpcRuntimeDataById(id);
            StolenInventory = npcRuntimeData.InventoryData;

        }

        public bool ExecuteCommand(object interactor)
        {
            EventBus.Push(new StealUIRequestEvent(this));
            return true;
        }
        
    }
}