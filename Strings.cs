using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    public class Strings
    {
        string str; 

        public void strInsert(char c)
        {
            str += c;
        }

        public void strRemove(int x)
        {
           str = str.Remove(x,1);
        }

        public bool strSearch(char c)
        {
            return str.Contains(c);
        }

        public char strAccess(int x)
        {
            return str[x];
        }

        public int strTraversal()
        {
            int x = 0;
            foreach(char c in str)
            {
                char y = c;
                x++;
            }
            return x;   
        }

        public void strSort()
        {
           str = new string(str.Order().ToArray());
        }

        public int strCount()
        {
            try
            {
                return str.Count();
            }
            catch (ArgumentNullException)
            {
                return 0;
            }
            
        }

        public void strWrite()
        {
            Console.WriteLine(str);
        }


    }
}
