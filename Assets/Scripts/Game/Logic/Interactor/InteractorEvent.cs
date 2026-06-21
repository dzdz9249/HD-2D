using Game.MFramework.Event;

namespace Game.Logic.Interactor
{
    public readonly struct InteractorChangeEvent : IEvent
    {
        public readonly InteractorBase target;
        public readonly bool isRange;

        public InteractorChangeEvent(InteractorBase target,bool isRange)
        {
            this.target = target;
            this.isRange = isRange;
        }
    }
    public readonly struct InteractorMenuRequestEvent : IEvent
    {
        public readonly InteractorBase target;

        public InteractorMenuRequestEvent(InteractorBase target)
        {
            this.target = target;
        }
    }
    
}