using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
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
            return prioQ.Dequeue();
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
