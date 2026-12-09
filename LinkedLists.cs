using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    /// <summary>
    /// linkedlists class is a generic class that provides a collection of elements organized in a linear sequence, allowing for efficient insertion, removal, and traversal of elements. It utilizes the built-in LinkedList<T> from the System.Collections.Generic namespace to manage the elements. The class includes methods for inserting, removing, searching, accessing, traversing, and sorting the linked list entries. It is designed to handle various data types, making it versatile for different use cases.
    /// </summary>
    /// <typeparam name="T"></typeparam>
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
