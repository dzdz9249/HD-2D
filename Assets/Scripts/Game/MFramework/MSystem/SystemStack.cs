using System.Collections.Generic;

namespace Game.MFramework.MSystem
{

    public static class SystemStack
    {
        private static Stack<SystemType> _stack = new Stack<SystemType>();

        public static SystemType Current => _stack.Count > 0 ? _stack.Peek() : SystemType.Explore;
        public static int Count => _stack.Count;

        public static void Push(SystemType system) => _stack.Push(system);
        public static SystemType Pop() => _stack.Pop();
    }
}