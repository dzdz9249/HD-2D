using Game.MFramework.Event;

namespace Game.Logic.GameMode
{
    public readonly struct GameModeChangeEvent : IEvent
    {
        public readonly GameModeEnum NewGameMode;
    
        public GameModeChangeEvent(GameModeEnum newGameMode)
        {
            NewGameMode = newGameMode;
        }
    }
}