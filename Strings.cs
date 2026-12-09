using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    /// <summary>
    /// Strings class is a utility class that provides methods for manipulating and analyzing strings. It allows for inserting characters, removing characters at specific positions, searching for characters, accessing characters by index, traversing the string to count its length, sorting the characters in the string, counting the total number of characters, and writing the string to the console. The class is designed to handle string operations in a straightforward manner, making it useful for various text processing tasks.
    /// </summary>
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
