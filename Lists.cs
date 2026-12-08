
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FinalProjectDataStructure
{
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
           return items.BinarySearch(value);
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
