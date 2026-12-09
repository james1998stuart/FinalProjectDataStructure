
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FinalProjectDataStructure
{
    /// <summary>
    /// lists class is a generic class that provides a collection of elements stored in a dynamic list. It allows for efficient storage and retrieval of data, as well as various operations such as inserting, removing, searching, accessing, traversing, and sorting the list elements. The class is designed to handle various data types, making it versatile for different use cases.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Lists<T>()
    {
        List<T> items = new List<T>();
        public void listInsert(T value)
        {
            items.Add(value);
        }

        public void listRemove(T value)
        {
            items.Remove(value);
        }

        public int listSearch(T value)
        {
           return items.IndexOf(value);
        }

        public T listAccess(int x)
        {
            return items[x];
        }

        public int listTraversal()
        {
            int x = 0;
            foreach(var y in items)
            {
                x++;
            }
            return x;
        }

        public void listSort()
        {
            items.Sort();
        }

        public int listSize()
        {
            return items.Count();
        }

    }
}
