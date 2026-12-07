namespace FinalProjectDataStructure
{
   
    using FinalProjectDataStructure;
    using System.Text;

    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            Array<int> myArr = new Array<int>(29);
            Benchmark bnch = new Benchmark();
            Stacks<int> myStack = new Stacks<int>();


            int z = 100;
            Dictionarys<int, string> dic = new Dictionarys<int, string>();
            
            string[] optionArray = { "ei", "ey", "a", "eigh", "ie", "ay", "ee" };
            for (int i = 1; i <= z; i++)
            {
                StringBuilder name = new StringBuilder();
                name.Append($"K{optionArray[rnd.Next(optionArray.Length)]}l{optionArray[rnd.Next(optionArray.Length)]}");
                Console.WriteLine(name.ToString());
                dic.dicInsert(i, name.ToString());
            }




                /*for (int i = 0; i < 100; i++)
                {
                    int z =  rnd.Next(1, 2000000);
                    int y = rnd.Next(1, 27);
                    Console.WriteLine(Benchmark.timeMe(myArr.arrayInsert, y, z));
                }*/

                /* for (int i = 0; i < 100; i++)
                 {
                     myStack.stackInsert(rnd.Next(1, 99));
                 }

                 myStack.stackTraversal();*/







            }

        /*public static void DSMENU()
        {
            Console.WriteLine("║       Select a data structure             ║");
            Console.WriteLine("║   1.  Array                               ║");
            Console.WriteLine("║   2.  List                                ║");
            Console.WriteLine("║   3.  Doubly Linked List                  ║");
            Console.WriteLine("║   4.  Stack                               ║");
            Console.WriteLine("║   5.  Queue                               ║");
            Console.WriteLine("║   6.  Priority Queue                      ║");
            Console.WriteLine("║   7.  Binary Heap                         ║");
            Console.WriteLine("║   8.  Dictionary                          ║");
            Console.WriteLine("║   9.  HashSet                             ║");

            /*switch (Console.ReadLine())
            {
                case 1
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                default:

            }
        }*/
        public static void dicPopulate(int z)
        {
            Dictionarys<int, string> dic = new Dictionarys<int, string>();
            Random rnd = new Random();
            string[] optionArray = { "ei", "ey", "a", "eigh", "ie", "ay" };
            for (int i = 1; i <= z; i++)
            {
                StringBuilder name = new StringBuilder();
                name.Append($"K{optionArray[rnd.Next(optionArray.Length)]}l{optionArray[rnd.Next(optionArray.Length)]}");
                dic.dicInsert(i, name.ToString());
            }


        }
    }
}
