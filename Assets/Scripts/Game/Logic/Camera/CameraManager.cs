using System;
using Game.Logic.GameMode;
using Game.MFramework.Event;
using Game.MFramework.Singleton;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.Logic.Camera
{
    public class CameraManager : SingletonMono<CameraManager>,IEventReceiver<GameModeChangeEvent>
    {
        
        [SerializeField] private GameObject followCameraObj;
        [SerializeField] private GameObject battleCameraObj;
        private CameraView currentCameraView;

        private CinemachineCamera  followCamera;

        protected override void Awake()
        {
            base.Awake();
            followCamera = followCameraObj.GetComponent<CinemachineCamera>();
        }

        private void OnEnable()
        {
            EventBus.Subscribe(this);
        }
        private void OnDisable()
        {
            EventBus.UnSubscribe(this);
        }

        public void SetFollowCamera(Transform target)
        {
            followCamera.Follow = target;
        }

        public void OnEvent(GameModeChangeEvent evt)
        {
            switch (evt.NewGameMode)
            {
                case GameModeEnum.Explore:
                    currentCameraView = CameraView.Follow;
                    followCameraObj.SetActive(true);
                    battleCameraObj.SetActive(false);
                    break;
                case GameModeEnum.InteractionMenu:
                    break;
                case GameModeEnum.Battle:
                    currentCameraView = CameraView.Battle;
                    followCameraObj.SetActive(false);
                    battleCameraObj.SetActive(true);
                    break;
                case GameModeEnum.Pause:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}