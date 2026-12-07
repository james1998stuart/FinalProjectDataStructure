using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    public class Dictionarys<TKey,TValue>
    {
        Dictionary<TKey, TValue> myDic = new Dictionary<TKey, TValue>();

        public void dicInsert(TKey key, TValue value)//xd
        {
            myDic.Add(key,value);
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
            myDic.OrderBy(x => x.Key);
        }

     
    }
}
