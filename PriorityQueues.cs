using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    /// <summary>
    /// priorityQueues class is a generic class that provides a collection of elements stored in a priority queue. It allows for efficient storage and retrieval of data based on priority levels. The class includes methods for inserting, removing, searching, accessing, traversing, and counting the elements in the priority queue. It is designed to handle various data types, making it versatile for different use cases.
    /// </summary>
    /// <typeparam name="TElement"></typeparam>
    /// <typeparam name="TPriority"></typeparam>
    public class PriorityQueues<TElement, TPriority>
    {

        PriorityQueue<TElement, TPriority> prioQ = new PriorityQueue<TElement, TPriority>();

        public void prioQInsert(TElement x, TPriority y)
        {
            prioQ.Enqueue(x, y);
        }

        public void prioQRemove()
        {
             prioQ.Dequeue();
        }


        public (bool, int) prioQSearch(TElement x)
        {
            int z = 0;
            foreach (var item in prioQ.UnorderedItems)
            {
                z++;
                if (item.Equals(x))
                {
                    return (true, z);
                }
            }

            return (false, z);
        }

        public TElement prioQAccess()
        {
            return prioQ.Peek();
        }

        public int prioQTraversal()
        {
            int x = 0;
            foreach (var item in prioQ.UnorderedItems)
            {
                x++;    
            }
            return x;
        }

 
        //Sorting makes 0 sense here.

        public int prioQCount()
        {
            return prioQ.Count;
        }

    }
}
