using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Timers;

namespace FinalProjectDataStructure
{
    /// <summary>
    ///  benchmark class is a utility class that provides methods to measure the execution time of various actions and functions. It uses the Stopwatch class to accurately measure the time taken by the provided actions or functions. The class includes several overloaded methods to handle different types of actions and functions, including those with parameters and return values. The measured time is returned in ticks, which can be used for performance analysis and optimization of code.
    /// </summary>
    public class Benchmark
    {
        /// <summary>
        /// this method takes an action as a parameter and returns the time it took to execute that action in ticks. It uses the Stopwatch class to measure the time taken by the action. The method starts the stopwatch, executes the action, stops the stopwatch, and then returns the elapsed ticks.    
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        public long timeMe(Action action)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action();
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }
        /// <summary>
        /// with the help of this method, you can measure the execution time of an action that takes an integer parameter. It starts a stopwatch, executes the action with the provided integer parameter, stops the stopwatch, and returns the elapsed ticks. This allows you to analyze the performance of actions that require an integer input.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        public long timeMe(Action<int> action, int x)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(x);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }
        /// <summary>
        /// Benchmark class provides a method to measure the execution time of an action that takes a generic parameter. It starts a stopwatch, executes the action with the provided generic parameter, stops the stopwatch, and returns the elapsed ticks. This allows you to analyze the performance of actions that require different types of input.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="action"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public long timeMe<T>(Action<T> action, T value)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(value);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }
        /// <summary>
        /// timeMe method in the Benchmark class allows you to measure the execution time of an action that takes two generic parameters. It starts a stopwatch, executes the action with the provided generic parameters, stops the stopwatch, and returns the elapsed ticks. This enables you to analyze the performance of actions that require multiple types of input.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="action"></param>
        /// <param name="value"></param>
        /// <param name="otherValue"></param>
        /// <returns></returns>
        public long timeMe<T, TElement>(Action<T,TElement> action, T value, TElement otherValue)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(value, otherValue);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }
        /// <summary>
        /// timeMe method in the Benchmark class allows you to measure the execution time of an action that takes a generic parameter and an integer parameter. It starts a stopwatch, executes the action with the provided parameters, stops the stopwatch, and returns the elapsed ticks. This enables you to analyze the performance of actions that require both a generic input and an integer input.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="action"></param>
        /// <param name="x"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public long timeMe<T>(Action<T, int> action, int x , T value)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            action(value, x);
            stopwatch.Stop();
            return stopwatch.ElapsedTicks;
        }

        /// <summary>
        /// timeMe method in the Benchmark class allows you to measure the execution time of a function that returns a result. It starts a stopwatch, executes the function, stops the stopwatch, and returns a tuple containing the elapsed ticks and the result of the function. This enables you to analyze the performance of functions that produce output.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="function"></param>
        /// <returns></returns>

        public (long time, T value) timeMe<T>(Func<T> function)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            T value = function();
            stopwatch.Stop();
            long time = stopwatch.ElapsedTicks;
            return (time, value);
        }
        /// <summary>
        /// timeMe method in the Benchmark class allows you to measure the execution time of a function that takes a generic parameter and returns a result. It starts a stopwatch, executes the function with the provided generic parameter, stops the stopwatch, and returns a tuple containing the elapsed ticks and the result of the function. This enables you to analyze the performance of functions that require input and produce output.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="function"></param>
        /// <param name="element"></param>
        /// <returns></returns>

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

