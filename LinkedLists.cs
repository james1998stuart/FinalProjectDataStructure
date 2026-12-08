using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    public class LinkedLists<T>
    {
        LinkedList<T> linkedList = new LinkedList<T>();
       
        public void linkedListInsert(T value)
        {
            linkedList.AddLast(value);
        }

        public void linkedListRemove(T value)
        {
            linkedList.Remove(value);
        }

        public bool linkedListSearch(T value)
        {

            return linkedList.Find(value) != null;
        }

        public T linkedListAccess()
        {
            T value = linkedList.First.Value;
            return value;
        }

        public int linkedListTraversal()
        {
            int x = 0;
            foreach (var y in linkedList)
            {
                x++;
            }
            return x;
        }

        public void linkedListSort()
        {
            var sortedList = new LinkedList<T>(linkedList.OrderBy(x => x));
            linkedList = sortedList;
        }

        public int linkedListSize()
        {
            return linkedList.Count();
        }
    }
}
