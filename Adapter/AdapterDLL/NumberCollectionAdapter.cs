using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterDLL
{
    public class NumberCollectionAdapter
    {
        public DynamicNumberArray ToDynamicArray(NumberSet set)
        {
            if (set == null) throw new ArgumentNullException(nameof(set));

            int[] rawElements = set.ToRawArray();
            DynamicNumberArray dynamicArray = new DynamicNumberArray(rawElements.Length);

            foreach (int num in rawElements)
            {
                dynamicArray.Add(num);
            }

            return dynamicArray;
        }

        // Converts a DynamicNumberArray into a NumberSet (automatically deduplicates)
        public NumberSet ToNumberSet(DynamicNumberArray array)
        {
            if (array == null) throw new ArgumentNullException(nameof(array));

            NumberSet set = new NumberSet();

            for (int i = 0; i < array.Count; i++)
            {
                set.Add(array.Get(i));
            }

            return set;
        }
    }
}
