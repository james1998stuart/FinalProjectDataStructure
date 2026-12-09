using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace FinalProjectDataStructure
{
    /// <summary>
    /// stacks class is a generic class that provides a collection of elements stored in a stack data structure. It allows for efficient storage and retrieval of data based on the Last-In-First-Out (LIFO) principle. The class includes methods for inserting, removing, searching, accessing, copying, traversing, and counting the elements in the stack. It is designed to handle various data types, making it versatile for different use cases.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Stacks <T>
    {
        Stack<T> stacker = new Stack<T>();
        Stack<T> throwAwayStack = new Stack<T>();
        public void stackInsert(T value)
        {
            stacker.Push(value);
        }

        public void stackRemove()
        {
            stacker.Pop();
        }

        public bool stackSearch(T value)
        {
            return stacker.Contains(value);
        }

        public T stackAccess()
        {
            return stacker.Peek();
        }

        public void stackCopy()
        {
            Stack<T> passStack = new Stack<T>(stacker);
            throwAwayStack = new Stack<T>(passStack);
        }
        public int stackTraversal()
        {
            int x = 0;
            while(x < stacker.Count)
            {
                throwAwayStack.Pop();
                x++;    
            }
            return x;
        }

        public int stackSize()
        {
            return stacker.Count();
        }

    }
}
