using System.Collections;
using Game.Logic.GameMode;
using Game.Logic.Input;
using Game.Logic.MScene.Events;
using Game.Logic.UI;
using Game.MFramework.Event;
using Game.MFramework.Singleton;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Game.Logic.MScene
{
    public class SceneLoadManager : SingletonMono<SceneLoadManager>
    {
        // [SerializeField] private AssetReference menuScene;
        public AssetReference activeScene;
        private AsyncOperationHandle<SceneInstance>? _currentSceneHandle;
        
        private bool _isLoaded;

        protected override void Awake()
        {
            base.Awake();
          
            
            // var loadHandle = Addressables.LoadSceneAsync(activeScene,LoadSceneMode.Additive);
            // _currentSceneHandle = loadHandle;
            //
            // loadHandle.Completed += (handle) =>
            // {
            //     if (handle.Status != AsyncOperationStatus.Succeeded)
            //     {
            //         return;
            //     }
            //     SceneManager.SetActiveScene(handle.Result.Scene);
            // };
        }

        private void Start()
        {
            // LoadScene(new SceneLoadRequest(activeScene,TransitionType.None,GameModeEnum.Explore,null));
        }

        public void LoadScene(SceneLoadRequest request)
        {
            if (_isLoaded) return;
            _isLoaded = true;
            StartCoroutine(LoadSceneCoroutine(request));
        }

        private IEnumerator LoadSceneCoroutine(SceneLoadRequest request)
        {
           try
           {
               //1.禁止所有操作
               InputSystemCtr.Instance.EnableInput(false);
               //2.设置过场样式
               TransitionManager.Instance.TransitionType = request.TransitionType;
               
               //3.淡入
               bool fadeInComplete = false;
               TransitionManager.Instance.FadeIn(0.5f,()=> fadeInComplete = true);
               yield return new WaitUntil(() => fadeInComplete);
             
               EventBus.Push(new SceneLoadWillChangeEvent(request.SceneReference,request.SourceGameMode,request.TargetGameMode));
               
               //4.卸载旧场景
               if (_currentSceneHandle.HasValue && _currentSceneHandle.Value.IsValid())
               {
                   yield return Addressables.UnloadSceneAsync(_currentSceneHandle.Value,true);
                   _currentSceneHandle = null;
               }
               
               //5. 加载目标场景
               var loadHandle = Addressables.LoadSceneAsync(request.SceneReference,LoadSceneMode.Additive,true);
               yield return loadHandle;
               if (loadHandle.Status == AsyncOperationStatus.Succeeded)
               {
                   _currentSceneHandle = loadHandle;
                   activeScene = request.SceneReference;
                   SceneManager.SetActiveScene(loadHandle.Result.Scene);
                   
                   //6.加载成功 发送事件
                   EventBus.Push(new SceneLoadCompleteEvent(loadHandle.Result.Scene,request.SourceGameMode,request.TargetGameMode));
               }
               else
               {
                   Debug.LogError($"LoadSceneAsync Error: {loadHandle.Status}");
                   yield break;
               }
               
               //7.如果是回探索场景，恢复人物和队伍
               if (request.TargetGameMode == GameModeEnum.Explore)
               {
                   //TODO:摄像机调整
                   yield return null;
               }
               
               //8.留一段时间黑场
               yield return new WaitForSecondsRealtime(0.2f);
               
               //9.淡出
               bool fadeOutComplete = false;
               TransitionManager.Instance.FadeOut(0.5f,()=> fadeOutComplete = true);
               yield return new WaitUntil(() => fadeOutComplete);
               
               //10.切换游戏模式
               GameModeManager.Instance.RequestChangeGameMode(request.TargetGameMode);
           }
           finally
           {
               request.Callback?.Invoke();
               InputSystemCtr.Instance.EnableInput(true);
               _isLoaded = false;
           }
        }
    }

    public struct SceneLoadRequest
    {
       public readonly AssetReference SceneReference;
       public readonly TransitionType TransitionType;
       public readonly GameModeEnum SourceGameMode;
       public readonly GameModeEnum TargetGameMode;
       public readonly string SpawnPointId;
       public UnityAction Callback;

       public SceneLoadRequest(AssetReference sceneReference, TransitionType transitionType, GameModeEnum targetGameMode, string spawnPointId,UnityAction callback = null)
       {
           SceneReference = sceneReference;
           TransitionType = transitionType;
           SourceGameMode = GameModeManager.Instance.CurrentGameMode;
           TargetGameMode = targetGameMode;
           SpawnPointId = spawnPointId;
           Callback = callback;
       }
    }
}