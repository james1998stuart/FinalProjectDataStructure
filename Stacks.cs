using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    public class Stacks <T>
    {
        Stack<T> stacker;
        public void stackInsert(T value)
        {
            stacker.Push(value);
        }

        public void stackRemove()
        {
            stacker.Pop();
        }

        /*public T stackSearch(T value)
        {

        }*/

    }
}
