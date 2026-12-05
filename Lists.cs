using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace FinalProjectDataStructure
{
    public class Lists<T>(int size)
    {
        List<T> items = new List<T>(size);
        public void listInsert(T value, int x)
        {
            items.Insert(x, value);
        }

        public void listRemove(T value)
        {
            items.Remove(value);
        }

        public int listSearch(T value)
        {
           return items.BinarySearch(value);
        }

        public T listAcces(int x)
        {
            return items[x];
        }

        public void listTraversal()
        {
            int x = 0;
            foreach(var y in items)
            {
                x++;
            }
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
