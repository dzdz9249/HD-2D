using System;

namespace Game.MFramework.Tools
{
    public class IndexableQueue<T>
    {
        private T[] _buffer;
        private int _head;
        private int _count;

        public int Count => _count;
        public int Capacity => _buffer.Length;
        public bool IsEmpty => _count == 0;

        // 默认初始容量
        public IndexableQueue() : this(4) { }

        public IndexableQueue(int capacity)
        {
            _buffer = new T[capacity];
            _head = 0;
            _count = 0;
        }

        // 入队（和 Queue 一模一样）
        public void Enqueue(T item)
        {
            if (_count == _buffer.Length)
                Array.Resize(ref _buffer, _buffer.Length * 2); // 自动扩容

            int index = (_head + _count) % _buffer.Length;
            _buffer[index] = item;
            _count++;
        }

        // 出队（和 Queue 一模一样）
        public T Dequeue()
        {
            if (_count == 0)
                throw new InvalidOperationException("Queue为空");

            T item = _buffer[_head];
            _buffer[_head] = default;
            _head = (_head + 1) % _buffer.Length;
            _count--;
            return item;
        }

        // 查看队头（不删除）
        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Queue为空");
            return _buffer[_head];
        }

        // 清空
        public void Clear()
        {
            Array.Clear(_buffer, 0, _buffer.Length);
            _head = 0;
            _count = 0;
        }

      
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException();

                int realIndex = (_head + index) % _buffer.Length;
                return _buffer[realIndex];
            }
        }
    }
    
}