using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace FinalProjectDataStructure
{
    /// <summary>
    /// Queues class is a generic class that provides a collection of elements organized in a first-in, first-out (FIFO) manner. It utilizes the built-in Queue<T> from the System.Collections.Generic namespace to manage the elements. The class includes methods for inserting, deleting, searching, accessing, traversing, and counting the elements in the queue. It is designed to handle various data types, making it versatile for different use cases.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Queues<T>
    {
        Queue<T> q = new Queue<T>();
        
        public void qInsert(T value)
        {
            q.Enqueue(value);
        }

        public void qDelete()
        {
            q.Dequeue();
        }

        public bool qSearch(T value)
        {
            return q.Contains(value);
        }

        public T qAccess()
        {
            return q.Peek();
        }

        public int qTraversal()
        {
            int y = 0;
            foreach(var x in q)
            {
                y++;
            }
            return y;
        }

        public int qSize()
        {
            return q.Count();
        }

        //sorting doesn't make sense with a queue. To take it out of order and arrange it in a certain way is data structure blasphemy. The point of a queue is the order it is in. FIFO

    }
}
