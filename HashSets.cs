using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    /// <summary>
    /// Hashsets class is a generic class that provides a collection of unique elements, allowing for efficient insertion, removal, and searching of elements. It utilizes the built-in HashSet<T> from the System.Collections.Generic namespace to manage the elements. The class includes methods for inserting, removing, searching, accessing, traversing, and counting the elements in the hash set. It is designed to handle various data types, making it versatile for different use cases.
    /// </summary>
    /// <typeparam name="TElement"></typeparam>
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
