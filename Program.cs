namespace FinalProjectDataStructure
{
    using FinalProjectDataStructure;
    internal class Program
    {
        static void Main(string[] args)
        {
            Array<int> myArr = new Array<int>(29);
            Console.WriteLine(Benchmark.timeMe(myArr.arrayInsert,5,100)
                );

        }
    }
}
