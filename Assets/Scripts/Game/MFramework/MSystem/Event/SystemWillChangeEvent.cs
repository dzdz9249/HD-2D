using Game.MFramework.Event;

namespace Game.MFramework.MSystem.Event
{
    public struct SystemWillChangeEvent : IEvent
    {
        public SystemType OldSystemType { get; private set; }
        public SystemType NewSystemType { get; private set; }

        public SystemWillChangeEvent(SystemType oldSystemType, SystemType newSystemType)
        {
            OldSystemType = oldSystemType;
            NewSystemType = newSystemType;
        }
    }
}