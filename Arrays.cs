using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    /// <summary>
    /// arrays class is a generic class that provides a collection of elements stored in a fixed-size array. It allows for efficient storage and retrieval of data based on index positions. The class includes methods for inserting, deleting, searching, accessing, traversing, and sorting the array elements. It is designed to handle various data types, making it versatile for different use cases.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="size"></param>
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
