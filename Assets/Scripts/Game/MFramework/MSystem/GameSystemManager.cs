using System;
using Game.MFramework.Event;
using Game.MFramework.MSystem.Event;
using Game.MFramework.Singleton;

namespace Game.MFramework.MSystem
{
    public class GameSystemManager : SingletonMono<GameSystemManager>
    {
        private SystemType _defaultSystemType = SystemType.Explore;

        protected override void Awake()
        {
            base.Awake();
            //SystemStack.Push(_defaultSystemType);
        }

        public void Start()
        {
            EnterSystem(_defaultSystemType);
        }

        public void EnterSystem(SystemType newSystem)
        {
            SystemType prevSystem = SystemStack.Current;
            EventBus.Push(new SystemWillChangeEvent(prevSystem,newSystem));
            SystemStack.Push(newSystem);
            EventBus.Push(new SystemChangeEvent(prevSystem,newSystem));
        }

        public void ExitCurrentSystem()
        {
            if (SystemStack.Count <= 1) return;

            SystemType currentSystem = SystemStack.Pop();
            SystemType newCurrent =  SystemStack.Current;
            EventBus.Push(new SystemWillChangeEvent(currentSystem,newCurrent));
            EventBus.Push(new SystemChangeEvent(currentSystem,newCurrent));
        }
    }
}