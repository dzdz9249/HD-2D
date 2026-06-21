using System;
using System.Collections.Generic;
using Game.Logic.GameMode;
using Game.Logic.Interactor;
using Game.Logic.MapCommands;
using Game.Logic.UI.Menu;
using Game.MFramework.Event;
using Game.MFramework.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace Game.Logic.UI
{
    public class InteractorUICtr : MonoBehaviour,
        IEventReceiver<InteractorChangeEvent>,
        IEventReceiver<InteractorMenuRequestEvent>,
        IEventReceiver<GameModeChangeEvent>
    {
        [SerializeField] private RectTransform _commandIconHandler;
        [SerializeField] private GameObject _commandIconPrefab;
        
        [SerializeField] private RectTransform _commandMenuHandler;
        [SerializeField] private GameObject _commandButtonPrefab;
        
        
        private ObjectPool<GameObject> _commandIconPool;
        private readonly List<GameObject> _activeIconList = new(8);
        
        private ObjectPool<GameObject> _commandMenuButtonPool;
        private readonly List<GameObject> _activeMenuButtonList = new(8);
        
        private IReadOnlyList<ICommandBase> _currentCommands;
        private Transform _headAnchor;

        private InteractorBase _currentInteractorNpc;
        
        private void OnEnable()
        {
            EventBus.Subscribe<InteractorChangeEvent>(this);
            EventBus.Subscribe<InteractorMenuRequestEvent>(this);
            EventBus.Subscribe<GameModeChangeEvent>(this);
        }
        private void OnDisable()
        {
            EventBus.UnSubscribe<InteractorChangeEvent>(this);
            EventBus.UnSubscribe<InteractorMenuRequestEvent>(this);
            EventBus.UnSubscribe<GameModeChangeEvent>(this);
        }

        private void Awake()
        {
            _commandIconHandler.gameObject.SetActive(false);
            _commandMenuHandler.gameObject.SetActive(false);
            InitPool();
        }

        // private void Update()
        // {
        //     if (GameModeManager.Instance.CurrentGameMode != GameModeEnum.InteractionMenu)
        //     {
        //         return;
        //     }
        //
        //     var input = InputSystemCtr.Instance;
        //     if (input.GetUICancelPressed())
        //     {
        //         CloseCommandMenu(true);
        //         GameModeManager.Instance.RequestChangeGameMode(GameModeEnum.Explore);
        //     }
        // }

        private void LateUpdate()
        {
            if (!_commandIconHandler.gameObject.activeSelf || _headAnchor == null) return;
            if (_currentInteractorNpc is null || !_currentInteractorNpc.isActiveAndEnabled)
            { 
                HideHeadIcon();
            }
            else
            { 
                UpdateHeadIconPosition();
            }
            
        }

        #region 对象池

        private void InitPool()
        {
            _commandIconPool = new ObjectPool<GameObject>(
                createFunc : ()=> Instantiate(_commandIconPrefab, _commandIconHandler),
                actionOnGet : (obj) =>
                {
                    obj.SetActive(true);
                    obj.transform.SetAsLastSibling();
                },
                actionOnRelease : (obj) => obj.SetActive(false),
                actionOnDestroy: Destroy,
                defaultCapacity: 8,
                maxSize: 20
            );
            
            _commandMenuButtonPool = new ObjectPool<GameObject>(
                createFunc : ()=> Instantiate(_commandButtonPrefab, _commandMenuHandler),
                actionOnGet : (obj) =>
                {
                    obj.SetActive(true);
                    obj.transform.SetAsLastSibling();
                },
                actionOnRelease : (obj) => obj.SetActive(false),
                actionOnDestroy: Destroy,
                defaultCapacity: 8,
                maxSize: 20
            );
        }

        // private void SyncPool(List<GameObject> activeList, ObjectPool<GameObject> pool,int targetCount)
        // {
        //     while (activeList.Count > targetCount)
        //     {
        //         int index = activeList.Count - 1;
        //         GameObject obj = activeList[index];
        //         pool.Release(obj);
        //         activeList.RemoveAt(index);
        //     }
        //
        //     while (activeList.Count < targetCount)
        //     {
        //         GameObject obj = pool.Get();
        //         activeList.Add(obj);
        //     }
        // }
        //
        // private void ReleaseAll(List<GameObject> activeList,ObjectPool<GameObject> pool)
        // {
        //     foreach (var obj in activeList)
        //     {
        //         pool.Release(obj);
        //     }
        //     activeList.Clear();
        // }

        #endregion

        #region 事件
        
        //玩家和npc交互事件 启动Icon
        public void OnEvent(InteractorChangeEvent evt)
        {
            _currentInteractorNpc = evt.target;
            if (!evt.isRange || evt.target == null)
            {
                HideHeadIcon();
                _activeMenuButtonList.Clear();
                _currentInteractorNpc = null;
            }
            else
            {
                _currentCommands = evt.target.VisibleCommands;
                _headAnchor = evt.target.HeadAnchor;
                ShowHeadIcon();
            }
        }
        //UI菜单事件 启动菜单
        public void OnEvent(InteractorMenuRequestEvent evt)
        {
            HideHeadIcon();
            ShowCommandMenu(evt.target);
        }
        //游戏模式切换
        public void OnEvent(GameModeChangeEvent evt)
        {
            switch (evt.NewGameMode)
            {
                case GameModeEnum.Explore:
                    if (_currentCommands is not null && _currentCommands.Count > 0) 
                    {
                      ShowHeadIcon();
                    }
                    break;
                case GameModeEnum.InteractionMenu:
                    return;
                case GameModeEnum.Battle:
                    break;
                case GameModeEnum.Pause:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        #endregion

        private void ShowHeadIcon()
        {
            if (_currentCommands == null || _currentCommands.Count == 0) return;
            _commandIconHandler.gameObject.SetActive(true);
            GlobalMethod.SyncPool(_activeIconList, _commandIconPool,_currentCommands.Count);
            for (int i = 0; i < _currentCommands.Count; i++)
            {
                var commandData = _currentCommands[i].CommandData;
                var obj = _activeIconList[i];
                obj.GetComponent<Image>().sprite = commandData.icon;
            }
            
        }

        private void UpdateHeadIconPosition()
        {
            var worldPos = _headAnchor.position;
            var screenPos = UnityEngine.Camera.main.WorldToScreenPoint(worldPos);
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(transform as RectTransform, screenPos, null, out var localPos))
            {
                _commandIconHandler.position = localPos;
            }
        }

        private void ShowCommandMenu(InteractorBase target)
        {
            GlobalMethod.SyncPool(_activeMenuButtonList, _commandMenuButtonPool,_currentCommands.Count);
            int buttonCount = _activeMenuButtonList.Count;
            if (buttonCount == 0) return;
            _commandMenuHandler.gameObject.SetActive(true);
            GameModeManager.Instance.RequestChangeGameMode(GameModeEnum.InteractionMenu);
            Button firstBtn = null;
            
            for (var index = 0; index < buttonCount; index++)
            {
                var button = _activeMenuButtonList[index];
                var cmd = _currentCommands[index];
                
                if (index == 0 && firstBtn == null)
                {
                    firstBtn = button.GetComponent<Button>();
                }
                
                ActionButtonMenuItem actionButtonMenuItem = button.GetComponent<ActionButtonMenuItem>();
                //lambda 捕获的是变量，不是变量的值；for 循环的 index 是同一个变量，循环结束后它的值就固定成了结束值。所以每次缓存新的值i
                var i = index;
                actionButtonMenuItem.SetButton(cmd.CommandData, () =>
                {
                    target.ExecuteCommandFromUI(i);
                    CloseCommandMenu(false);
                });
            }

            if (firstBtn is not null)
            {
                firstBtn.Select();
                EventSystem.current.SetSelectedGameObject(firstBtn.gameObject);
            }
        }

        private void CloseCommandMenu(bool restoreHeadIcon)
        {
            HideCommandMenu();
            if (restoreHeadIcon)
            {
                ShowHeadIcon();
            }
            else
            {
                HideHeadIcon();
            }
        }

        private void HideHeadIcon()
        {
            _commandIconHandler?.gameObject.SetActive(false);
            GlobalMethod.ReleaseAll(_activeIconList, _commandIconPool);
        }

        private void HideCommandMenu()
        {
            _commandMenuHandler?.gameObject.SetActive(false);
            GlobalMethod.ReleaseAll(_activeMenuButtonList, _commandMenuButtonPool);
        }
        
    }
}