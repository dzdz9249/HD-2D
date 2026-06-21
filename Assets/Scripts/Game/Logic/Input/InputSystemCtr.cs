using System;
using Game.Logic.GameMode;
using Game.MFramework.Event;
using Game.MFramework.Singleton;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Logic.Input
{
    public class InputSystemCtr : SingletonMono<InputSystemCtr>,IEventReceiver<GameModeChangeEvent>
    {
        private CharacterInputActions _inputActions;
        private bool _initialized = false;
        private ActiveMap _activeMap = ActiveMap.Player;
        #region 生命周期

        protected override void Awake()
        {
            base.Awake();
            if (!_initialized)
            {
                _inputActions = new CharacterInputActions();
                _inputActions.UI.Enable(); 
                _inputActions.Player.Enable(); 
                _initialized = true;
            }
        }
        private void OnEnable()
        {
            EventBus.Subscribe<GameModeChangeEvent>(this);
        }
        private void OnDisable()
        {
            EventBus.UnSubscribe<GameModeChangeEvent>(this);
        }

        private void OnDestroy()
        {
            _inputActions.Dispose();
        }
        #endregion

        public void EnableInput(bool enable)
        {
            if (enable)
            {
                _inputActions.Enable();
            }
            else
            {
                _inputActions.Disable();
            }
        }

        public Vector2 GetMovementInput()
        {
            if (!_initialized || _activeMap != ActiveMap.Player)
            {
                // Debug.Log($"GetMovementInput Vector2.zero");
                return Vector2.zero;
            }
            return _inputActions.Player.Move.ReadValue<Vector2>();
        }

        public bool GetPlayerConfirmPressed()
        {
            if (!_initialized || _activeMap != ActiveMap.Player)
            {
                return false;
            }
            return _inputActions.Player.Confirm.WasPressedThisFrame();
        }

        public bool GetUICancelPressed()
        {
            if (!_initialized || _activeMap != ActiveMap.UI)
            {
                return false;
            }
            return _inputActions.UI.Cancel.WasPressedThisFrame();
        }
        
       public bool GetUIMenuPressed()
       {
           if (!_initialized || _activeMap != ActiveMap.Player)
           {
               return false;
           }
       
           return _inputActions.UI.Menu.WasPressedThisFrame();
       }
        
        public void OnEvent(GameModeChangeEvent evt)
        {
            _activeMap =  GetMapFromGameMode(evt.NewGameMode);
            switch (_activeMap)
            {
                case ActiveMap.Player:
                    _inputActions.Player.Move.Enable();
                    _inputActions.Player.Confirm.Enable();
                    _inputActions.UI.Move.Disable();
                    _inputActions.UI.Cancel.Disable();
                    break;
                case ActiveMap.UI:
                    _inputActions.Player.Move.Disable();
                    _inputActions.Player.Confirm.Disable();
                    _inputActions.UI.Move.Enable();
                    _inputActions.UI.Cancel.Enable();
                    break;
                case ActiveMap.Battle:
                    break;
                case ActiveMap.None:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
        }

        private ActiveMap GetMapFromGameMode(GameModeEnum gameMode)
        {
            switch (gameMode)
            {
                case GameModeEnum.Explore:
                    return ActiveMap.Player;
                case GameModeEnum.InteractionMenu:
                    return ActiveMap.UI;
                case GameModeEnum.Battle:
                    return ActiveMap.Battle;
                case GameModeEnum.Pause:
                    return ActiveMap.UI;
                default:
                    return ActiveMap.Player;
            }
        }
        
    }
}