using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Assignment Phase 3. Implement as a binary min-heap.

    /// <summary>
    /// A minimum-priority queue implemented as a binary min-heap.
    ///
    /// Items with lower integer priority values should be returned before
    /// items with higher priority values.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    /// </summary>
    public sealed class MinPriorityQueue<T>
    {
        // The list stores the physical representation of the binary heap.
        // Your implementation is responsible for preserving the min-heap invariant.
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
            // 1. Append the new entry at the end.
            // 2. Restore the heap invariant upward.
            //throw new NotImplementedException();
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
            // TODO:
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("The dispatch queue is empty.");
            }
            // 1. Reject an empty queue.
            T root = _heap[0].Item;
            if (_heap.Count == 1)
            {
                _heap.RemoveAt(0);
                return root;
            }
            // 2. Remember the root: that is the minimum.
            _heap[0] = _heap[_heap.Count - 1];
            _heap.RemoveAt(_heap.Count - 1);
            SiftDown(0);
            
            // 3. Move the final heap entry to the root and remove the final slot.
            // 4. If anything remains, restore the invariant downward.
            // 5. Return the old root.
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
            // TODO: compare the entry with its parent and swap while needed.
        }
        
        private void SiftDown(int index)
        {
            // TODO:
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
            // Compare the current entry with its children.
            // If a child should come first, swap with the smaller-priority child.
            //throw new NotImplementedException();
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

        /// <summary>
        /// Stores one item together with the priority used by the heap.
        /// </summary>
        private readonly struct Entry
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
