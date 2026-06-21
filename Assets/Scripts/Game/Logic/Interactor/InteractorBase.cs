using System.Collections.Generic;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.GameMode;
using Game.Logic.MapCommands;
using Game.Logic.Party;
using Game.MFramework.Event;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Logic.Interactor
{
    public class InteractorBase : MonoBehaviour,IEventReceiver<InteractorRefreshData>, IEventReceiver<InteractorMenuRequestEvent>,IEventReceiver<GameModeChangeEvent>
    {
        [Header("对话框锚点")]
        public Transform HeadAnchor;
        
        private CharacterDefSO _currentInteractor;
        private ICommandBase[] _commands;
        //不管任何条件 存储任何交互者的指令
        // private readonly List<CommandData> _commandsDataList = new List<CommandData>(8);
        // public IReadOnlyList<CommandData> Commands => _commandsDataList;
        //只存储可以显示的交互指令
        private List<ICommandBase> _visibleCommands = new List<ICommandBase>();
        public IReadOnlyList<ICommandBase> VisibleCommands => _visibleCommands;

        protected virtual void Start()
        {
            InitData();
            InitView();
        }

        private void OnDisable()
        {
            EventBus.UnSubscribe<InteractorRefreshData>(this);
            EventBus.UnSubscribe<InteractorMenuRequestEvent>(this);
            EventBus.UnSubscribe<GameModeChangeEvent>(this);
            ClearCacheCommands();
        }

        private void OnEnable()
        {
            EventBus.Subscribe<InteractorRefreshData>(this);
            EventBus.Subscribe<InteractorMenuRequestEvent>(this);
            EventBus.Subscribe<GameModeChangeEvent>(this);
        }
      
        private void InitData()
        {
            ClearCacheCommands();
            CacheCommands();
            RefreshCommands();
        }

        private void InitView()
        {
            RefreshTalkDialog();
        }

        public virtual void Interact(CharacterDefSO interactor)
        {
            if (VisibleCommands.Count > 0) 
            {
                EventBus.Push(new InteractorMenuRequestEvent(this));
            }
        }

        public virtual void OnFocus(CharacterDefSO interactor)
        {
            //CacheCommands();
           
            InitData();
            _currentInteractor = interactor;
            // HeadAnchor.gameObject.SetActive(false);
            PushEvent(true);
        }

        public virtual void OnExitFocus(CharacterDefSO interactor)
        {
            // ClearCacheCommands();
            PushEvent(false);
            RefreshTalkDialog();
        }

        private void CacheCommands() => _commands = GetComponents<ICommandBase>();

        private void ClearCacheCommands()
        {
            _commands = null;
            _currentInteractor = null;
            // _commandsDataList.Clear();
            _visibleCommands.Clear();
        }

        private void RefreshTalkDialog()
        {
            if (_visibleCommands.Count > 0)
            {
                HeadAnchor.gameObject.SetActive(true);
            }
            else
            {
                HeadAnchor.gameObject.SetActive(false);
            }
        }

        private void RefreshCommands()
        {
            // _commandsDataList.Clear();
            _visibleCommands.Clear();
            for (int i = 0; i < _commands.Length; i++)
            {
                ICommandBase command = _commands[i];
                // _commandsDataList.Add(command.CommandData);
                //检测其他队友可否显示
                List<CharacterProfession> professions = PartyManager.Instance.GetPartyAllProfession();
                if (!command.CanShow(professions)) continue;
                _visibleCommands.Add(command);
            }

            if (_visibleCommands.Count > 1)
            {
                _visibleCommands.Sort((a, b) => a.CommandData.order.CompareTo(b.CommandData.order));
               // HeadAnchor.gameObject.SetActive(false);
            }

            // if (_commandsDataList.Count > 1)
            // {
            //     _commandsDataList.Sort((a, b) => a.order.CompareTo(b.order));
            // }
            
        }

        public void PushEvent(bool isRange)
        {
            if (!isRange)
            {
                RefreshTalkDialog();
            }
            EventBus.Push(new InteractorChangeEvent(this,isRange));
          
        }
        
        public bool ExecuteCommandFromUI(int index)
        {
            if (_visibleCommands.Count <= index || index < 0) return false;
            ICommandBase command = _visibleCommands[index];
            
            command.ExecuteCommand(_currentInteractor);
            return true;

        }

        public void OnEvent(InteractorRefreshData evt)
        {
            RefreshCommands();
            RefreshTalkDialog();
        }

        public void OnEvent(InteractorMenuRequestEvent evt)
        {
            HeadAnchor.gameObject.SetActive(false);
        }

        public void OnEvent(GameModeChangeEvent evt)
        {
            if (evt.NewGameMode == GameModeEnum.Explore)
            {
                RefreshTalkDialog();
            }
        }
    }
}