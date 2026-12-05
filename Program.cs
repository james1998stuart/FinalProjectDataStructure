namespace FinalProjectDataStructure
{
   
    using FinalProjectDataStructure;
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            Array<int> myArr = new Array<int>(29);
            Benchmark bnch = new Benchmark();

            for (int i = 0; i < 100; i++)
            {
                int z =  rnd.Next(1, 2000000);
                int y = rnd.Next(1, 27);
                Console.WriteLine(Benchmark.timeMe(myArr.arrayInsert, y, z));
            }
              

        }
    }
}
