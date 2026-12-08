using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Timers;

namespace FinalProjectDataStructure
{
    public class Benchmark
    {
        public long timeMe(Action action)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action();
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }
        public long timeMe(Action<int> action, int x)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(x);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }
        public long timeMe<T>(Action<T> action, T value)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(value);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }
        public long timeMe<T, TElement>(Action<T,TElement> action, T value, TElement otherValue)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(value, otherValue);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }

        public long timeMe<T>(Action<T, int> action, int x , T value)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(value, x);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }



        public (long time, T value) timeMe<T>(Func<T> function)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            T value = function();
            stopwatch.Stop();
            long time = stopwatch.ElapsedTicks;
            return (time, value);
        }

        /*public (long time, TResult value)timeMe<T,TElement, TResult>(Func<T, TElement, TResult> function, T value, TElement element)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            TResult tupleReturn = function(value, element);
            stopwatch.Stop();
            long time = stopwatch.ElapsedTicks;
            return (time, tupleReturn);
        }*/

        public (long time, TResult value) timeMe<T , TResult>(Func<T, TResult> function, T element)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            TResult value = function(element);
            stopwatch.Stop();
            long time = stopwatch.ElapsedTicks;
            return (time, value);
        }
    }
}

