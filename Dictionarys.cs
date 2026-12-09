using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    /// <summary>
    /// dictionarys class is a generic class that provides a collection of key-value pairs, allowing for efficient storage and retrieval of data based on unique keys. It utilizes the built-in Dictionary<TKey, TValue> from the System.Collections.Generic namespace to manage the key-value pairs. The class includes methods for inserting, removing, searching, accessing, traversing, and sorting the dictionary entries. It is designed to handle various data types for both keys and values, making it versatile for different use cases.
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public class Dictionarys<TKey,TValue>
    {
        Dictionary<TKey, TValue> myDic = new Dictionary<TKey, TValue>();

        public void dicInsert(TKey key, TValue value)//xd
        {
            try
            {
                myDic.Add(key, value);
            }
            catch (ArgumentException)
            {
                Console.WriteLine("An element with Key = \"{0}\" already exists.", key);
            }
        }

        public void dicRemove(TKey key)//Lol!!!11!!
        {
            myDic.Remove(key);
        }

        public bool dicSearch(TKey key)
        {
            return myDic.ContainsKey(key);
        }

        public TValue dicAccess(TKey key)
        {
            myDic.TryGetValue(key, out TValue x);
            return x;
        }

        public int dicTraveral()
        {
            int x = 0;
            foreach(KeyValuePair<TKey, TValue> item  in myDic)
            {
                x++;
            }
            return x;
        }

        public void dicSort()
        {
            myDic =  myDic.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
        }

     
    }
}
