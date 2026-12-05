using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    public class Stacks <T>
    {
        Stack<T> stacker;
        Stack<T> throwAwayStack;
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
            
        }
        public void stackTraversal()
        {
            
        }

        public int stackSize()
        {
            return stacker.Count();
        }

    }
}
