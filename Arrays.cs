using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    public class Arrays<T>(int size)
    {
        T[] array = new T[size];

        public void arrayInsert(T value, int index)
        {
            array[index] = value;
        }
        
        public void arrayDelete(int index)
        {
            array[index] = default(T);
        }

        public int arraySearch(T value)
        {
            return array.IndexOf<T>(value);
        }   
        
        public T arrayAccess(int index)
        {
            return array[index];
        }

        public int arrayTraversal()
        {
            int y = 0;
            foreach (var x in array)
            {
                y++;
            }
            return y;
        }

        public void arraySort()
        {
            Array.Sort(array);
        }

        public int arraySize()
        {
            return array.Length;
        }
    }
}
