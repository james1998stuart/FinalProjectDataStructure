using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    public class HashSets<TElement>
    {
        HashSet<TElement> hashSet = new HashSet<TElement>();

        public void hashInsert(TElement x)
        {
            hashSet.Add(x);
        }

        public void hashRemove(TElement x)
        {
            hashSet.Remove(x);
        }

        public bool hashSearch(TElement x)
        {
            return hashSet.TryGetValue(x, out TElement result);
        }

        public TElement hashAccess(TElement x)
        {
            if(hashSet.TryGetValue(x,out TElement result))
            {
                return result;
            }
            return default(TElement);
        }

        public int hashTraversal()
        {
            int z = 0;
            TElement y;
            foreach(TElement x in hashSet)
            {
                y = x;
                z++;
            }
            return z;
        }

        public int hashCount()
        {
            return hashSet.Count;
        }

        //Hashsets cannot be put in any order. 

    }
}
