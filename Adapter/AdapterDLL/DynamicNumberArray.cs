using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterDLL
{
    public class DynamicNumberArray
    {
        private int[] _items;
        public int Count { get; private set; }

        public DynamicNumberArray(int initialCapacity = 4)
        {
            if (initialCapacity < 1) initialCapacity = 4;
            _items = new int[initialCapacity];
            Count = 0;
        }

        public void Add(int number)
        {
            if (Count == _items.Length)
            {
                Resize(_items.Length * 2);
            }
            _items[Count++] = number;
        }

        public int Get(int index)
        {
            if (index < 0 || index >= Count)
                throw new IndexOutOfRangeException("Index is out of bounds.");
            return _items[index];
        }

        public void Set(int index, int value)
        {
            if (index < 0 || index >= Count)
                throw new IndexOutOfRangeException("Index is out of bounds.");
            _items[index] = value;
        }

        private void Resize(int newCapacity)
        {
            int[] newArray = new int[newCapacity];
            Array.Copy(_items, newArray, Count);
            _items = newArray;
        }

        public override string ToString()
        {
            int[] activeItems = new int[Count];
            Array.Copy(_items, activeItems, Count);
            return $"[ {string.Join(", ", activeItems)} ]";
        }
    }
}
