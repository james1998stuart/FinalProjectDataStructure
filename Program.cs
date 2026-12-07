namespace FinalProjectDataStructure
{
   
    using FinalProjectDataStructure;
    using System.Globalization;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;

    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            Array<int> myArr = new Array<int>(29);
            Benchmark bnch = new Benchmark();
            Stacks<int> myStack = new Stacks<int>();
            PriorityQueues<string, int> myPrioQ = new PriorityQueues<string, int>();
            HashSets<int> myHash = new HashSets<int>();
            int z = 100;
            Dictionarys<int, string> myDic = new Dictionarys<int, string>();

            Console.WriteLine("What value of N? 10,100,1000,5000,10000?");
            int N = int.Parse(Console.ReadLine());
            prioQPopulate(myPrioQ, N);
            myPrioQ.prioQTraversal();
            dicPopulate(myDic,N);
            hashPopulate(myHash,N);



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
        public static string[] names = ["Liam", "Olivia", "Noah", "Emma", "Oliver",
    "Charlotte", "James", "Amelia", "Elijah", "Sophia",
    "William", "Isabella", "Henry", "Ava", "Lucas",
    "Mia", "Benjamin", "Evelyn", "Theodore", "Harper",
    "Mateo", "Luna", "Levi", "Camila", "Sebastian",
    "Gianna", "Daniel", "Elizabeth", "Jack", "Eleanor",
    "Michael", "Ella", "Alexander", "Abigail", "Owen",
    "Sofia", "Asher", "Avery", "Samuel", "Scarlett",
    "Ethan", "Emily", "Leo", "Aria", "Jackson",
    "Penelope", "Mason", "Chloe", "Ezra", "Layla"];
        public static void prioQPopulate(PriorityQueues<string, int> prioQ, int n)
        {
            Random rnd = new Random();
            while (prioQ.prioQCount() < n)
            {

                StringBuilder name = new StringBuilder();
                name.Append(names[rnd.Next(0, names.Length)]);
                name.Append(" "+names[rnd.Next(0, names.Length)]);
                int x = rnd.Next(1, 4);
                prioQ.prioQInsert(name.ToString(), x);
                name.Clear();
            }
        }

        public static void hashPopulate(HashSets<int> myHash, int n)
        {
            Random rnd = new Random();
            while(myHash.hashCount() < n)
            {
                myHash.hashInsert(rnd.Next(0,1001));
            }
        }
        public static void dicPopulate(Dictionarys<int, string> dic, int z)
        {
            
            Random rnd = new Random();
            string[] optionArray = { "ei", "ey", "a", "eigh", "ie", "ay", "ae", "ai"};
            for (int i = 1; i <= z; i++)
            {
                StringBuilder name = new StringBuilder();
                name.Append($"K{optionArray[rnd.Next(optionArray.Length)]}l{optionArray[rnd.Next(optionArray.Length)]}");
                dic.dicInsert(i, name.ToString());
            }


        }
    }
}
