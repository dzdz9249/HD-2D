using Game.MFramework.Event;

namespace Game.MFramework.MSystem.Event
{
    public struct SystemChangeEvent : IEvent
    {
        public SystemType OldSystemType { get; private set; }
        public SystemType NewSystemType { get; private set; }

        public SystemChangeEvent(SystemType oldSystemType, SystemType newSystemType)
        {
            OldSystemType = oldSystemType;
            NewSystemType = newSystemType;
        }
    }
}