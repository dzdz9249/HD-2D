using System;
using Game.Logic.MScene.Events;
using Game.MFramework.Event;
using Game.MFramework.Singleton;
using UnityEngine;

namespace Game.Logic.GameMode
{
    public class GameModeManager : SingletonMono<GameModeManager>,IEventReceiver<SceneLoadCompleteEvent>
    {
        [HideInInspector]public GameModeEnum CurrentGameMode;

        protected override void Awake()
        {
            base.Awake();
            // CurrentGameMode = GameModeEnum.Explore;
        }

        private void Start()
        {
            // ApplyChangeGameMode(CurrentGameMode);
        }

        private void OnEnable()
        {
            EventBus.Subscribe<SceneLoadCompleteEvent>(this);
        }

        private void OnDisable()
        {
            EventBus.UnSubscribe<SceneLoadCompleteEvent>(this);
        }

        public void RequestChangeGameMode(GameModeEnum newGameMode)
        {
            if (VerifyChangeGameMode(newGameMode))
            {
                ApplyChangeGameMode(newGameMode);
            }
        }

        private bool VerifyChangeGameMode(GameModeEnum newGameMode)
        {
            return true;
        }

        private void ApplyChangeGameMode(GameModeEnum newGameMode)
        {
            CurrentGameMode = newGameMode;
            EventBus.Push(new GameModeChangeEvent(CurrentGameMode));
        }

        public void OnEvent(SceneLoadCompleteEvent evt)
        {
            if (CurrentGameMode != evt.TargetGameMode)
            {
                RequestChangeGameMode(evt.TargetGameMode);
            }
        }
    }
}