using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Timers;

namespace FinalProjectDataStructure
{
    public class Benchmark
    {
        public static long timeMe(Action action)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action();
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }
        public static long timeMe(Action<int> action, int x)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(x);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }

        public static long timeMe<T>(Action<T, int> action, int x , T value)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(value, x);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }


        public static long timeMe<T>(Func<T> function)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            function();
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }
    }
}

