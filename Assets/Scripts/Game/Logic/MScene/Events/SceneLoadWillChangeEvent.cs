using Game.MFramework.Event;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace Game.Logic.MScene.Events
{
    public readonly struct SceneLoadWillChangeEvent : IEvent
    {
        public readonly AssetReference LoadedScene;
        public readonly GameModeEnum  SourceGameMode;
        public readonly GameModeEnum  TargetGameMode;

        public SceneLoadWillChangeEvent(AssetReference loadedScene, GameModeEnum sourceGameMode, GameModeEnum targetGameMode)
        {
            LoadedScene = loadedScene;
            SourceGameMode = sourceGameMode;
            TargetGameMode = targetGameMode;
        }
    }
};

