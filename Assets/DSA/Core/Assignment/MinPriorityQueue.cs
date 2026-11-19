using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    
    public sealed class MinPriorityQueue<T>
    {
        
        private readonly List<Entry> _heap = new List<Entry>();

        /// <summary>
        /// Number of items currently stored in the queue.
        /// </summary>
        public int Count => _heap.Count;

        /// <summary>
        /// Adds an item with the supplied priority.
        /// Lower priority values are removed before higher priority values.
        /// </summary>
        public void Enqueue(T item, int priority)
        {
            // TODO:
            _heap.Add(new Entry(item,priority));
            SiftUp(_heap.Count-1);
        }

        /// <summary>
        /// Returns the minimum-priority item without removing it.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the queue is empty.
        /// </exception>
        public T Peek()
        {
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("The dispatch queue is empty.");
            }
            
            return _heap[0].Item;
        }

        /// <summary>
        /// Removes and returns the minimum-priority item.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the queue is empty.
        /// </exception>
        public T Dequeue()
        {
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("The dispatch queue is empty.");
            }

            T root = _heap[0].Item;
            if (_heap.Count == 1)
            {
                _heap.RemoveAt(0);
                return root;
            }

            _heap[0] = _heap[_heap.Count - 1];
            _heap.RemoveAt(_heap.Count - 1);
            SiftDown(0);
            
            Console.WriteLine(_heap);
            return root;
        }
        
        private void SiftUp(int index)
        {
            while (true)
            {
                if (_heap[index].Priority < _heap[ParentIndex(index)].Priority)
                {
                    Swap(index,ParentIndex(index));
                    index = ParentIndex(index);
                }
                else
                {
                    break;
                }
            }
        }
        
        private void SiftDown(int index)
        {
            while (true)
            {
                if (LeftChildIndex(index) >= _heap.Count)
                {
                    break;
                }

                int childIndex = LeftChildIndex(index);
 
                if (RightChildIndex(index) < _heap.Count && _heap[LeftChildIndex(index)].Priority > _heap[RightChildIndex(index)].Priority)
                {
                    childIndex = RightChildIndex(index);
                } 
                
                if (_heap[index].Priority > _heap[childIndex].Priority)
                {
                    Swap(index, childIndex);
                    index = childIndex;
                }

                else
                {
                    break;
                }
            }
        }

        private static int ParentIndex(int index)
        {
            return (index - 1) / 2;
        }

        private static int LeftChildIndex(int index)
        {
            return 2 * index + 1;
        }

        private static int RightChildIndex(int index)
        {
            return 2 * index + 2;
        }

        private void Swap(int a, int b)
        {
            Entry temp = _heap[a];
            _heap[a] = _heap[b];
            _heap[b] = temp;
        }
        
        public Entry PeekEntry()
        {
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("The dispatch queue is empty.");
            }
            
            return _heap[0];
        }

        /// <summary>
        /// Stores one item together with the priority used by the heap.
        /// </summary>
        public readonly struct Entry 
        {
            public Entry(T item, int priority)
            {
                Item = item;
                Priority = priority;
            }

            public T Item { get; }
            public int Priority { get; }
        }
    }
}
