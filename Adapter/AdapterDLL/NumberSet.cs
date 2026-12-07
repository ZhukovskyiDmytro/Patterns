using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterDLL
{
    public class NumberSet
    {
        private readonly List<int> _elements = new List<int>();

        public int Count => _elements.Count;

        public bool Add(int number)
        {
            if (_elements.Contains(number))
                return false; 
            _elements.Add(number);
            return true;
        }

        public bool Remove(int number) => _elements.Remove(number);

        public bool Contains(int number) => _elements.Contains(number);

        public int[] ToRawArray() => _elements.ToArray();

        public override string ToString() => $"{{ {string.Join(", ", _elements)} }}";
    }
}
