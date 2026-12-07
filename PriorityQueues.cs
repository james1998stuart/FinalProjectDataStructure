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


        public bool prioQSearch(TElement x)
        {
            foreach(var item in prioQ.UnorderedItems)
            {
                if (item.Equals(x))
                {
                    return true;
                }
            }

            return false;
        }

        public TElement prioQAccess()
        {
            return prioQ.Dequeue();
        }

        public void prioQTraversal()
        {
             foreach(var item in prioQ.UnorderedItems)
            {
                Console.WriteLine(item);    
            }
        }

 
        //Sorting makes 0 sense here.

        public int prioQCount()
        {
            return prioQ.Count;
        }

    }
}
