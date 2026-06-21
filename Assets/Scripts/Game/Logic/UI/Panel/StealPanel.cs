using System;
using System.Collections.Generic;
using Game.Logic.Inventory;
using Game.Logic.Inventory.Data;
using Game.Logic.MapCommands;
using Game.Logic.UI.Events;
using Game.Logic.UI.MButton;
using Game.MFramework.Event;
using Game.MFramework.Tools;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Pool;
using UnityEngine.UI;
using Debug = System.Diagnostics.Debug;

namespace Game.Logic.UI.Panel
{
    public class StealPanel :UIBase,IEventReceiver<StealUIRefreshEvent>
    {
        [SerializeField]private GameObject _stealButtonPrefab;
        private ObjectPool<GameObject>  _stealButtonPool;
        private List<GameObject> _stealButtonObjs = new List<GameObject>(10);
        private List<StealButton> _stealButtons;
        
        [SerializeField] private Image commandIcon;
        public ICommandBase CurrentCommand { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            InitPool();
        }

        public void OnEnable()
        {
            EventBus.Subscribe<StealUIRefreshEvent>(this);
        }
        
        private void OnDisable()
        {
            EventBus.UnSubscribe<StealUIRefreshEvent>(this);
            GlobalMethod.ReleaseAll(_stealButtonObjs, _stealButtonPool);
        }
        
        protected override void CloseSelf()
        {
            base.CloseSelf();
            GlobalMethod.ReleaseAll(_stealButtonObjs, _stealButtonPool);
        }
        
        private void InitPool()
        {
            _stealButtonPool = new ObjectPool<GameObject>(
                createFunc : ()=> Instantiate(_stealButtonPrefab, transform),
                actionOnGet : (obj) =>
                {
                    obj.SetActive(true);
                    obj.transform.SetAsLastSibling();
                },
                actionOnRelease : (obj) =>
                {
                    obj.SetActive(false);
                },
                actionOnDestroy: Destroy,
                defaultCapacity: 10,
                maxSize: 50
            );
            
        }
        public void Setup(ICommandBase command)
        {
            CurrentCommand =  command;
            commandIcon.sprite = command.CommandData.icon;
          
            StealUICommand stealUICommand = command as StealUICommand;

            InventoryData stolenInventoryData = stealUICommand.StolenInventory;
            List<InventoryItemSlot> inventoryList = stolenInventoryData.CurrentItems;
            
            RefreshStealButtons(inventoryList);
        }



        public void RefreshStealButtons(List<InventoryItemSlot> inventoryList)
        {
            GlobalMethod.SyncPool(_stealButtonObjs,_stealButtonPool,inventoryList.Count);

            StealUICommand stealUICommand = CurrentCommand as StealUICommand;
            InventoryData stolenInventoryData = stealUICommand.StolenInventory;
            //InventoryData stealInventoryData = InventoryManager.Instance.PlayerInventoryData;
            InventoryData stealInventoryData = PlayerInventory.PlayerInventoryData;
            _stealButtons = new List<StealButton>();
            for (int i = 0; i < inventoryList.Count; i++)
            {
                InventoryItemSlot inventoryItem =  inventoryList[i];
                SwapItemData swapItemData = new SwapItemData(inventoryItem,stealInventoryData, stolenInventoryData,1);
                GameObject stealButtonObj = _stealButtonObjs[i];
                StealButton stealButton = stealButtonObj.GetComponent<StealButton>();
                // stealButton.StealBtn.OnDeselect(null);
                _stealButtons.Add(stealButton);
                Debug.Assert(stealUICommand, nameof(stealUICommand) + " != null");
                stealButton.Init(swapItemData,OnStealConfirm);
                if (i == 0)
                {
                    CurrentSelectedBtn = stealButtonObj.GetComponent<Button>();
                    SetDefaultSelectionBtn();
                }
            }
        }

        public void OnStealConfirm(SwapItemData swapItemData)
        {
            StealUICommand stealUICommand = CurrentCommand as StealUICommand;
            stealUICommand.StealCommand.ExecuteCommand(swapItemData);
            //RefreshStealButtons(stealUICommand.StolenInventory.CurrentItems);
        }
        
        public override void EnableButtonInteractor(bool enable)
        {
            if (_stealButtons is not { Count: > 0 }) return;
            
            foreach (StealButton stealButton in _stealButtons)
            {
                stealButton.StealBtn.interactable = enable;
            }

            if (enable)
            {
                //FirstBtn = _stealButtons[0].GetComponent<Button>();
                SetDefaultSelectionBtn();
            }
        }

        public void OnEvent(StealUIRefreshEvent evt)
        {
            StealUICommand stealUICommand = CurrentCommand as StealUICommand;
            RefreshStealButtons(stealUICommand.StolenInventory.CurrentItems);
        }
        
    }

    public class SwapItemData
    {
        public InventoryItemSlot ItemSlotData;
        public InventoryData TargetInventory;
        public InventoryData SourceInventory;
        public int Count;
        // public UnityAction OnStolenDone;

        public SwapItemData(InventoryItemSlot itemSlotData , InventoryData targetInventory, InventoryData sourceInventory,int count)
        {
            ItemSlotData = itemSlotData;
            TargetInventory = targetInventory;
            SourceInventory = sourceInventory;
            Count = count;
        }
    }
}