using Game.MFramework.Event;
using UnityEngine.SceneManagement;

namespace Game.Logic.MScene.Events
{
    public readonly struct SceneLoadCompleteEvent : IEvent
    {
        public readonly Scene LoadedScene;
        public readonly GameModeEnum  SourceGameMode;
        public readonly GameModeEnum  TargetGameMode;

        public SceneLoadCompleteEvent(Scene loadedScene, GameModeEnum sourceGameMode, GameModeEnum targetGameMode)
        {
            LoadedScene = loadedScene;
            SourceGameMode = sourceGameMode;
            TargetGameMode = targetGameMode;
        }
    }
};

