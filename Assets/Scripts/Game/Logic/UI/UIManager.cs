using System;
using System.Collections.Generic;
using System.Linq;
using Game.Logic.GameMode;
using Game.Logic.Input;
using Game.Logic.Interactor;
using Game.Logic.UI.Events;
using Game.Logic.UI.Menu;
using Game.Logic.UI.MScriptableObject;
using Game.Logic.UI.Panel;
using Game.Logic.UI.Popup;
using Game.MFramework.Event;
using Game.MFramework.MSystem;
using Game.MFramework.MSystem.Event;
using Game.MFramework.Singleton;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Game.Logic.UI
{
    public class UIManager : SingletonMono<UIManager>,
        IEventReceiver<SystemWillChangeEvent>,
        IEventReceiver<SystemChangeEvent>,
        IEventReceiver<InteractorMenuRequestEvent>,
        IEventReceiver<InquireRequestEvent>,
        IEventReceiver<RecruitUIRequestEvent>,
        IEventReceiver<StealUIRequestEvent>,
        IEventReceiver<ConfirmPopupRequestEvent>,
        IEventReceiver<TipsPopupRequestEvent>,
        IEventReceiver<ShopUIRequestEvent>
    {
        [Header("配置")] public UISystemConfigSO systemConfig;
        public Transform uiRoot;

        public string uiPath = "UI/Windows";

        // 对象池：缓存所有UI实例
        //TODO: 对象池应该缓存asset 不应该是实例
        protected Dictionary<string, UIBase> _uiPool = new();

        // 当前系统所有UI（用于读取优先级）
        protected List<UIBase> _currentSystemUIs = new();

        // UI打开栈（后进先出，解决恢复顺序问题）
        protected Stack<UIBase> _uiOpenStack = new();

        // 系统UI状态缓存（切系统保存打开状态，切回恢复）
        protected Dictionary<SystemType, Stack<UIBase>> _systemUISnapshot = new();

        // 模态弹窗标记（阻断下层交互）
        protected UIBase _modalUI;

        // 全屏UI打开前的栈快照（key=全屏UI，value=打开前的栈状态）
        private Dictionary<UIBase, List<UIBase>> _fullScreenSnapshots = new Dictionary<UIBase, List<UIBase>>();
        
        
        
        protected override void Awake()
        {
            base.Awake();
        }


        public void Update()
        {
            var input = InputSystemCtr.Instance;
            var gameMode = GameModeManager.Instance;
            if (input.GetUICancelPressed())
            {
                CloseTopUI();
            }

            if (input.GetUIMenuPressed())
            {
                OpenBagMenu();
            }
            
            if (_uiOpenStack.Count == 0 && gameMode.CurrentGameMode == GameModeEnum.InteractionMenu)
            {
                gameMode.RequestChangeGameMode(GameModeEnum.Explore);
            }
        }

        #region 启用/停用

        protected virtual void OnEnable()
        {
            EventBus.Subscribe<SystemWillChangeEvent>(this);
            EventBus.Subscribe<SystemChangeEvent>(this);
            EventBus.Subscribe<InteractorMenuRequestEvent>(this);
            EventBus.Subscribe<InquireRequestEvent>(this);
            EventBus.Subscribe<RecruitUIRequestEvent>(this);
            EventBus.Subscribe<StealUIRequestEvent>(this);
            EventBus.Subscribe<ConfirmPopupRequestEvent>(this);
            EventBus.Subscribe<TipsPopupRequestEvent>(this);
            EventBus.Subscribe<ShopUIRequestEvent>(this);
        }

        protected virtual void OnDisable()
        {
            EventBus.UnSubscribe<SystemWillChangeEvent>(this);
            EventBus.UnSubscribe<SystemChangeEvent>(this);
            EventBus.UnSubscribe<InteractorMenuRequestEvent>(this);
            EventBus.UnSubscribe<InquireRequestEvent>(this);
            EventBus.UnSubscribe<RecruitUIRequestEvent>(this);
            EventBus.UnSubscribe<StealUIRequestEvent>(this);
            EventBus.UnSubscribe<ConfirmPopupRequestEvent>(this);
            EventBus.UnSubscribe<TipsPopupRequestEvent>(this);
            EventBus.UnSubscribe<ShopUIRequestEvent>(this);
        }

        #endregion

        #region UI 显示/隐藏

        //
        // //打开UI（支持：多窗口叠加、重复打开保护、入栈）
        // public T ShowUI<T>() where T : UIBase 
        // {
        //     string uiName = typeof(T).Name;
        //     Debug.Log($"UI: ShowUI {uiName}");
        //     var ui = GetFromPool(uiName);
        //
        //     // 重复打开保护，已经打开直接返回
        //     // if (ui.gameObject.activeSelf)
        //     //     return ui as T;
        //
        //     int myPriority = GetPriority(uiName);
        //     bool isModal = systemConfig.GetIsModal(SystemStack.Current, uiName);
        //
        //     // 高优只隐藏【优先级更低+非模态】UI，支持多窗口叠加
        //     if (isModal)
        //     {
        //         // 模态弹窗标记
        //         _modalUI = ui;
        //         ui.transform.SetAsLastSibling();
        //         EnableAllUIBtnInteractor(false);
        //     }
        //     else
        //     {
        //         foreach (var uiItem in _currentSystemUIs)
        //         {
        //             int p = GetPriority(uiItem.uiTypeName);
        //             bool itemIsModal = systemConfig.GetIsModal(SystemStack.Current, uiItem.uiTypeName);
        //             if (p < myPriority && uiItem.gameObject.activeSelf && !itemIsModal)
        //             {
        //                 uiItem.Hide();
        //             }
        //         }
        //     }
        //     
        //     ui.Show();
        //     // 入栈，记录打开顺序
        //     Debug.Log($"UI: _uiOpenStack Push uiName {ui.uiTypeName}");
        //     _uiOpenStack.Push(ui);
        //     return ui as T;
        // }
        //
        // /// <summary>关闭UI（支持：顺序恢复、支持关闭顶层）</summary>
        // public void CloseUI<T>() where T : UIBase
        // {
        //     string uiName = typeof(T).Name;
        //     if (!_uiPool.TryGetValue(uiName, out var ui)) return;
        //
        //     CloseUI(ui);
        // }
        //
        // /// <summary>关闭顶层UI（ESC一键返回）</summary>
        // public void CloseTopUI()
        // {
        //     if (_uiOpenStack.Count == 0) return;
        //     var topUI = _uiOpenStack.Peek();
        //     CloseUI(topUI);
        // }
        //
        // public void CloseUI(UIBase ui)
        // {
        //     Debug.Log($"UI: CloseUI {ui.uiTypeName}");
        //     ui.Hide();
        //
        //     // 出栈
        //     //if (_uiOpenStack.Count > 0 && _uiOpenStack.Peek() == ui)
        //     if (_uiOpenStack.Count > 0)
        //     {
        //         UIBase popUi = _uiOpenStack.Pop();
        //         Debug.Log($"UI: _uiOpenStack 弹出uiName {popUi.uiTypeName}");
        //     }
        //     
        //     // 清除模态标记
        //     if (_modalUI == ui)
        //     {
        //         _modalUI = null;
        //         EnableAllUIBtnInteractor(true);
        //     }
        //
        //     // 按打开栈顺序恢复上一个，不是乱恢复最高优先级
        //     if (_uiOpenStack.Count > 0)
        //     {
        //         var prevUI = _uiOpenStack.Peek();
        //         if (!prevUI.gameObject.activeSelf)
        //             prevUI.Show();
        //     }
        // }
        //

        #endregion

        #region 显示/隐藏/关闭

        /// <summary>
        /// 打开UI（懒加载）
        /// </summary>
        public T ShowUI<T>() where T : UIBase
        {
            string uiName = typeof(T).Name;
            Debug.Log($"UI: ShowUI {uiName}");

            // 1. 懒加载/从池里拿UI
            var ui = GetFromPool(uiName);
            if (ui == null)
            {
                Debug.LogError($"UI: 无法加载 {uiName}");
                return null;
            }
            // 2. 获取配置
            UIType uiType = systemConfig.GetUIType(SystemStack.Current, uiName);
            ui.uiTypeName = uiName;
            ui.uiType = uiType;
            
            switch (uiType)
            {
                case UIType.FullScreen:
                    // 全屏UI：创建快照，隐藏当前所有打开的UI
                    CreateSnapshotForFullScreen(ui);
                    HideAllOpenUI();
                    break;
                case UIType.UnFullScreen:
                    // 非全屏UI：仅被当前全屏管理，不主动隐藏其他非全屏
                    // 若当前有全屏，非全屏直接叠加
                    break;
                case UIType.Modal:
                    // 模态UI：独占，禁用其他交互
                    _modalUI = ui;
                    ui.transform.SetAsLastSibling();
                    EnableAllUIBtnInteractor(false);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            
            // 4. 显示UI并入栈
            ui.Show();
            ui.SetDefaultSelectionBtn();
            _uiOpenStack.Push(ui);

            return ui as T;
        }

        /// <summary>
        /// 隐藏UI（不销毁，状态保留）
        /// </summary>
        public void HideUI<T>() where T : UIBase
        {
            string uiName = typeof(T).Name;
            if (!_uiPool.TryGetValue(uiName, out var ui)) return;
            ui.Hide();
        }

        /// <summary>
        /// 关闭UI（出栈、销毁/回池，退出后不恢复）
        /// </summary>
        public void CloseUI(UIBase ui)
        {
            if (ui == null) return;
            string uiName = ui.uiTypeName;
            UIType uiType = systemConfig.GetUIType(SystemStack.Current, uiName);

            Debug.Log($"UI: CloseUI {uiName}");

            // 1. 关闭UI
            ui.OnClose();

            // 2. 出栈（如果是栈顶）
            if (_uiOpenStack.Count > 0 && _uiOpenStack.Peek() == ui)
            {
                _uiOpenStack.Pop();
            }

            // 3. 处理模态UI关闭
            if (_modalUI == ui)
            {
                _modalUI = null;
                EnableAllUIBtnInteractor(true);
            }

            // 4. 处理全屏UI关闭（关键：恢复快照）
            if (uiType == UIType.FullScreen)
            {
                RestoreSnapshotForFullScreen(ui);
                _fullScreenSnapshots.Remove(ui);
            }

            // 5. 从对象池移除并销毁
            if (_uiPool.ContainsKey(uiName))
            {
                _uiPool.Remove(uiName);
                Destroy(ui.gameObject);
            }

            // 6. 恢复栈顶UI的交互和显示
            if (_uiOpenStack.Count > 0)
            {
                var prevUI = _uiOpenStack.Peek();
                if (!prevUI.gameObject.activeSelf)
                {
                    prevUI.Show();
                    prevUI.SetDefaultSelectionBtn();
                }
            }
        }

        /// <summary>
        /// 关闭栈顶UI（ESC一键返回）
        /// </summary>
        public void CloseTopUI()
        {
            if (_uiOpenStack.Count == 0) return;
            var topUI = _uiOpenStack.Peek();
            CloseUI(topUI);
        }

        #endregion

        #region 快照与恢复逻辑

        // 为全屏UI创建快照，记录打开前的栈状态
        private void CreateSnapshotForFullScreen(UIBase fullScreenUI)
        {
            if (_fullScreenSnapshots.ContainsKey(fullScreenUI)) return;
            // 复制当前栈的所有UI，作为快照
            var snapshot = new List<UIBase>(_uiOpenStack);
            _fullScreenSnapshots.Add(fullScreenUI, snapshot);
        }

        // 全屏UI关闭时，恢复快照中的UI状态
        private void RestoreSnapshotForFullScreen(UIBase fullScreenUI)
        {
            if (!_fullScreenSnapshots.TryGetValue(fullScreenUI, out var snapshot)) return;

            // 清空当前栈，恢复快照中的UI
            _uiOpenStack.Clear();
            foreach (var ui in snapshot)
            {
                ui.Show();
                _uiOpenStack.Push(ui);
            }

            // 恢复栈顶UI的交互
            if (_uiOpenStack.Count > 0)
            {
                _uiOpenStack.Peek().SetDefaultSelectionBtn();
            }
        }

        // 隐藏所有打开的UI（全屏UI打开时调用）
        private void HideAllOpenUI()
        {
            foreach (var ui in _uiOpenStack)
            {
                ui.Hide();
            }
        }

        #endregion

        #region 工具方法

        private int GetPriority(string uiName)
        {
            var currentSystem = SystemStack.Current;
            var entries = systemConfig.GetUIEntries(currentSystem);
            var entry = entries.Find(e => e.uiName == uiName);
            return entry != null ? entry.priority : 0;
        }

        // 检查是否是模态弹窗
        private bool GetIsModal(string uiName)
        {
            var currentSystem = SystemStack.Current;
            return systemConfig.GetIsModal(currentSystem, uiName);
        }

        private void EnableAllUIBtnInteractor(bool enable)
        {
            foreach (var ui in _uiOpenStack)
            {
                ui.EnableButtonInteractor(enable);
            }
        }

        /// <summary>是否存在模态弹窗（下层UI不可点击）</summary>
        public bool HasModalUI() => _modalUI != null;

        #endregion

        #region 对象池

        private UIBase GetFromPool(string uiName)
        {
            if (_uiPool.TryGetValue(uiName, out var ui))
                return ui;

            GameObject prefab = Resources.Load<GameObject>($"{uiPath}/{uiName}");
            Assert.IsNotNull(prefab, $"prefab加载为null, 路径为{uiPath}/{uiName}");
            GameObject inst = Instantiate(prefab, uiRoot);
            ui = inst.GetComponent<UIBase>();
            _uiPool[uiName] = ui;
            return ui;
        }

        #endregion

        #region 系统切换事件（支持：保存UI状态，切回自动恢复）

        public void OnEvent(SystemWillChangeEvent evt)
        {
            // 系统切换时，保存当前栈快照，清空栈和模态UI
            _systemUISnapshot[evt.OldSystemType] = new Stack<UIBase>(_uiOpenStack);
            _uiOpenStack.Clear();
            _modalUI = null;

            // 隐藏所有当前系统的UI
            foreach (var ui in _uiPool.Values)
            {
                ui.Hide();
            }
        }

        public void OnEvent(SystemChangeEvent evt)
        {
            OnSystemChanged(evt.OldSystemType, evt.NewSystemType);
        }

        private void OnSystemChanged(SystemType from, SystemType to)
        {
            // 恢复目标系统的UI栈快照
            if (_systemUISnapshot.TryGetValue(to, out var snapshot))
            {
                _uiOpenStack = new Stack<UIBase>(snapshot);
                foreach (var ui in _uiOpenStack)
                {
                    ui.Show();
                }
                _systemUISnapshot.Remove(to);
            }
        }

        #endregion

        #region 业务代码事件

        public void OnEvent(InteractorMenuRequestEvent evt)
        {
            ActionMenu actionMenu = ShowUI<ActionMenu>();
            InteractorManager interactorManager = InteractorManager.Instance;
            actionMenu.RefreshActionMenu(interactorManager.CurrentInteractorNpc, interactorManager.CurrentCommands);
        }

        public void OnEvent(InquireRequestEvent evt)
        {
            InquirePanel panel = ShowUI<InquirePanel>();
            panel.Setup(evt.Command);
        }

        public void OnEvent(RecruitUIRequestEvent evt)
        {
            RecruitPanel panel = ShowUI<RecruitPanel>();
            panel.Setup(evt.Command);
        }

        public void OnEvent(StealUIRequestEvent evt)
        {
            StealPanel panel = ShowUI<StealPanel>();
            panel.Setup(evt.Command);
        }

        public void OnEvent(ConfirmPopupRequestEvent evt)
        {
            ConfirmPopup popup = ShowUI<ConfirmPopup>();
            popup.Setup(evt.Message, evt.ConfirmAction, evt.CancelAction);
        }

        public void OnEvent(TipsPopupRequestEvent evt)
        {
            TipsPopup popup = ShowUI<TipsPopup>();
            popup.Setup(evt.Message, evt.ConfirmDone);
        }

        public void OnEvent(ShopUIRequestEvent evt)
        {
            ShopPanel panel = ShowUI<ShopPanel>();
            panel.Setup(evt.ShopInventory);
        }

        #endregion

        private void OpenBagMenu()
        {
            BagMenu bagMenu = ShowUI<BagMenu>();
            bagMenu.Setup();
            GameModeManager.Instance.RequestChangeGameMode(GameModeEnum.InteractionMenu);
        }
        
    }
}