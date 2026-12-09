namespace FinalProjectDataStructure
{
   
    using FinalProjectDataStructure;
    using System.Collections;
    using System.Globalization;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;
    using static System.Runtime.InteropServices.JavaScript.JSType;

    internal class Program
    {
        /// <summary>
        /// main method in the Program class serves as the entry point for the application. It initializes various data structures, populates them with random data, and benchmarks their performance for different operations such as insertion, access, deletion, searching, traversal, and sorting. The method prompts the user to input a value for N, which determines the size of the data structures to be tested. It then outputs the time taken for each operation along with relevant results, providing insights into the efficiency of each data structure implementation.
        ///
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Random rnd = new Random();
            Benchmark bnch = new Benchmark();

            Stacks<string> myStack = new Stacks<string>();
            PriorityQueues<string, int> myPrioQ = new PriorityQueues<string, int>();
            HashSets<int> myHash = new HashSets<int>();
            Dictionarys<int, string> myDic = new Dictionarys<int, string>();
            Strings myStr = new Strings();
            LinkedLists<int> myLinkedList = new LinkedLists<int>();
            Lists<string> myList = new Lists<string>();
            Queues<string> myQ = new Queues<string>();


            Console.WriteLine("What value of N? 10,100,1000,5000,10000?");
            int N = int.Parse(Console.ReadLine());
            Arrays<int> myArr = new Arrays<int>(N);

            prioQPopulate(myPrioQ, N);
            Console.WriteLine("Priority Queue populated");
            dicPopulate(myDic,N);
            Console.WriteLine("Dictionary Populated");
            hashPopulate(myHash,N);
            Console.WriteLine("Hash populated");
            arrayPopulate(myArr, N);
            Console.WriteLine("Array populated");
            linkedListPopulate(myLinkedList, N);
            Console.WriteLine("Linked List populated");
            listPopulate(myList, N);
            Console.WriteLine("List populated");
            qPopulate(myQ, N);
            Console.WriteLine("Queue populated");
            stackPopulate(myStack, N);
            Console.WriteLine("Stack populated");
            stringPopulate(myStr, N);
            Console.WriteLine("String populated");

            Console.WriteLine("Done populating!!");
            Console.WriteLine("\nArray\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myArr.arrayInsert, rnd.Next(N), rnd.Next(N))); 
            Console.WriteLine("Access ticks: "+bnch.timeMe(myArr.arrayAccess, rnd.Next(N)).time);
            Console.WriteLine("Deletion ticks: "+ bnch.timeMe(myArr.arrayDelete, rnd.Next(N)));
            var arraySearchResult = bnch.timeMe(myArr.arraySearch, rnd.Next(N));
            Console.WriteLine("Search ticks: " + arraySearchResult.time + " Result: " + arraySearchResult.value);
            var arrayTraversalResult = bnch.timeMe(myArr.arrayTraversal);
            Console.WriteLine("Traversal ticks: "+ arrayTraversalResult.time+" Operations: "+arrayTraversalResult.value);
            Console.WriteLine("Sort ticks: " + bnch.timeMe(myArr.arraySort));

            Console.WriteLine("\nList\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myList.listInsert, names[rnd.Next(names.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myList.listAccess, rnd.Next(N)).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myList.listRemove, names[rnd.Next(names.Length)]));
            var listSearchResult = bnch.timeMe(myList.listSearch, "James Luna");//my name + my childhood dog's name combined.
            Console.WriteLine("Search ticks: " + listSearchResult.time + " Result: " + listSearchResult.value);
            var listTraversalResult = bnch.timeMe(myList.listTraversal);
            Console.WriteLine("Traversal ticks: " + listTraversalResult.time + " Operations: " + listTraversalResult.value);
            Console.WriteLine("Sort ticks: " + bnch.timeMe(myList.listSort));

            Console.WriteLine("\nStack\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myStack.stackInsert, names[rnd.Next(names.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myStack.stackAccess).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myStack.stackRemove));   
            var stackSearchResult = bnch.timeMe(myStack.stackSearch, "James Luna");
            Console.WriteLine("Search ticks: " + stackSearchResult.time + " Result: " + stackSearchResult.value);
            myStack.stackCopy();
            var stackTraversalResult = bnch.timeMe(myStack.stackTraversal);
            Console.WriteLine("Traversal ticks: " + stackTraversalResult.time + " Operations: " + stackTraversalResult.value);

            Console.WriteLine("\nQueue\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myQ.qInsert, names[rnd.Next(names.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myQ.qAccess).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myQ.qDelete));
            var queueSearchResult = bnch.timeMe(myQ.qSearch, "James Luna");
            Console.WriteLine("Search ticks: " + queueSearchResult.time + " Result: " + queueSearchResult.value);
            var queueTraversalResult = bnch.timeMe(myQ.qTraversal);
            Console.WriteLine("Traversal ticks: " + queueTraversalResult.time + " Operations: " + queueTraversalResult.value);

            Console.WriteLine("\nString\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myStr.strInsert, alphabet[rnd.Next(alphabet.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myStr.strAccess, rnd.Next(N)).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myStr.strRemove, rnd.Next(N)));
            var stringSearchResult = bnch.timeMe(myStr.strSearch, alphabet[rnd.Next(alphabet.Length)]);
            Console.WriteLine("Search ticks: " + stringSearchResult.time + " Result: " + stringSearchResult.value);
            var stringTraversalResult = bnch.timeMe(myStr.strTraversal);
            Console.WriteLine("Traversal ticks: " + stringTraversalResult.time + " Operations: " + stringTraversalResult.value);
            Console.WriteLine("Sort ticks: " + bnch.timeMe(myStr.strSort));

            Console.WriteLine("\nLinked List\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myLinkedList.linkedListInsert, rnd.Next()));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myLinkedList.linkedListAccess).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myLinkedList.linkedListRemove, rnd.Next(N)));
            var linkedListSearchResult = bnch.timeMe(myLinkedList.linkedListSearch, rnd.Next(N));
            Console.WriteLine("Search ticks: " + linkedListSearchResult.time + " Result: " + linkedListSearchResult.value);
            var linkedListTraversalResult = bnch.timeMe(myLinkedList.linkedListTraversal);
            Console.WriteLine("Traversal ticks: " + linkedListTraversalResult.time + " Operations: " + linkedListTraversalResult.value);
            Console.WriteLine("Sort Ticks: " + bnch.timeMe(myLinkedList.linkedListSort));

            Console.WriteLine("\nDictionary\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myDic.dicInsert, N+1, names[rnd.Next(names.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myDic.dicAccess, rnd.Next(N)).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myDic.dicRemove, rnd.Next(N)));
            var dicSearchResult = bnch.timeMe(myDic.dicSearch, rnd.Next(N));
            Console.WriteLine("Search ticks: " + dicSearchResult.time + " Result: " + dicSearchResult.value);
            var dicTraversalResult = bnch.timeMe(myDic.dicTraveral);
            Console.WriteLine("Traversal ticks: " + dicTraversalResult.time + " Operations: " + dicTraversalResult.value);
            Console.WriteLine("Sort ticks: " + bnch.timeMe(myDic.dicSort));

            Console.WriteLine("\nPriority Queue\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myPrioQ.prioQInsert, "James Luna", rnd.Next(1, 4)));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myPrioQ.prioQAccess).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myPrioQ.prioQRemove));
            var prioQSearchResult = bnch.timeMe(myPrioQ.prioQSearch, names[rnd.Next(names.Length)]);
            Console.WriteLine("Search ticks: " + prioQSearchResult.time + " Result: " + prioQSearchResult.value);
            var prioQTraversalResult = bnch.timeMe(myPrioQ.prioQTraversal);
            Console.WriteLine("Traversal ticks: " + prioQTraversalResult.time + " Operations: " + prioQTraversalResult.value);

            Console.WriteLine("\nHashSet\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myHash.hashInsert, rnd.Next(N)));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myHash.hashAccess, rnd.Next(N)).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myHash.hashRemove, rnd.Next(N)));
            var hashSearchResult = bnch.timeMe(myHash.hashSearch, rnd.Next(N));
            Console.WriteLine("Search ticks: " + hashSearchResult.time + " Result: " + hashSearchResult.value);
            var hashTraversalResult = bnch.timeMe(myHash.hashTraversal);
            Console.WriteLine("Traversal ticks: " + hashTraversalResult.time + " Operations: " + hashTraversalResult.value);

            Console.WriteLine("Done benchmarking!!");







        }
        public static char[] alphabet = ['a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z'];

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
        /// <summary>
        /// prioQPopulate method in the Program class populates a PriorityQueues instance with random names and priorities. It takes a PriorityQueues object and an integer n as parameters. The method generates random names by combining two names from a predefined array and assigns a random priority between 1 and 3. It continues to insert elements into the priority queue until it reaches the specified size n. This method is useful for testing and benchmarking the performance of the priority queue implementation.
        /// </summary>
        /// <param name="prioQ"></param>
        /// <param name="n"></param>
        public static void prioQPopulate(PriorityQueues<string, int> prioQ, int n)
        {
            Random rnd = new Random();
            StringBuilder name = new StringBuilder();
            while (prioQ.prioQCount() < n)
            {

                
                name.Append(names[rnd.Next(0, names.Length)]);
                name.Append(" "+names[rnd.Next(0, names.Length)]);
                int x = rnd.Next(1, 4);
                prioQ.prioQInsert(name.ToString(), x);
                name.Clear();
            }
        }
        /// <summary>
        /// hashpopulate method in the Program class populates a HashSets instance with random integers. It takes a HashSets object and an integer n as parameters. The method generates random integers between 0 and 2n and inserts them into the hash set until it reaches the specified size n. This method is useful for testing and benchmarking the performance of the hash set implementation.
        /// </summary>
        /// <param name="myHash"></param>
        /// <param name="n"></param>
        public static void hashPopulate(HashSets<int> myHash, int n)
        {
            Random rnd = new Random();
            while(myHash.hashCount() < n)
            {
                myHash.hashInsert(rnd.Next(0,n+n));
            }
        }
        /// <summary>
        /// dicPopulate method in the Program class populates a Dictionarys instance with random key-value pairs. It takes a Dictionarys object and an integer z as parameters. The method generates random names by combining two name fragments from a predefined array and assigns them to unique integer keys. It continues to insert key-value pairs into the dictionary until it reaches the specified size z. This method is useful for testing and benchmarking the performance of the dictionary implementation.
        /// </summary>
        /// <param name="dic"></param>
        /// <param name="z"></param>
        public static void dicPopulate(Dictionarys<int, string> dic, int z)
        {
            StringBuilder name = new StringBuilder();
            Random rnd = new Random();
            string[] optionArray = { "ei", "ey", "a", "eigh", "ie", "ay", "ae", "ai"};
            for (int i = 1; i <= z; i++)
            {
                
                name.Append($"K{optionArray[rnd.Next(optionArray.Length)]}l{optionArray[rnd.Next(optionArray.Length)]}");
                dic.dicInsert(i, name.ToString());
                name.Clear();
            }
        }

        /// <summary>
        /// linkedListPopulate method in the Program class populates a LinkedLists instance with random integers. It takes a LinkedLists object and an integer n as parameters. The method generates random integers and inserts them into the linked list until it reaches the specified size n. This method is useful for testing and benchmarking the performance of the linked list implementation.
        /// </summary>
        /// <param name="linked"></param>
        /// <param name="n"></param>
        public static void linkedListPopulate(LinkedLists<int> linked, int n)
        {
            Random rnd = new Random();
            while(linked.linkedListSize() < n)
            {
                linked.linkedListInsert(rnd.Next());
            }
            
        }
        /// <summary>
        /// arrayPopulate method in the Program class populates an Arrays instance with random integers. It takes an Arrays object and an integer n as parameters. The method generates random integers and inserts them into the array at sequential indices until it reaches the specified size n. This method is useful for testing and benchmarking the performance of the array implementation.
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="n"></param>
        public static void arrayPopulate(Arrays<int> arr, int n)
        {
            Random rnd = new Random();
            int i = 0;
            for(int x = 0; x < n; x++)
            {
                arr.arrayInsert(rnd.Next(), i);
                    i++;
            }
        }
        /// <summary>
        /// listPopulate method in the Program class populates a Lists instance with random names. It takes a Lists object and an integer n as parameters. The method generates random names by combining two names from a predefined array and inserts them into the list until it reaches the specified size n. This method is useful for testing and benchmarking the performance of the list implementation.
        /// </summary>
        /// <param name="myList"></param>
        /// <param name="n"></param>
        public static void listPopulate(Lists<string> myList, int n)
        {
            Random rnd = new Random();
            StringBuilder name = new StringBuilder();
            while (myList.listSize() < n)
            {
                
                name.Append(names[rnd.Next(0, names.Length)]);
                name.Append(" " + names[rnd.Next(0, names.Length)]);
                myList.listInsert(name.ToString());
                name.Clear();
            }
        }
        /// <summary>
        /// qPopulate method in the Program class populates a Queues instance with random names. It takes a Queues object and an integer n as parameters. The method generates random names by combining two names from a predefined array and inserts them into the queue until it reaches the specified size n. This method is useful for testing and benchmarking the performance of the queue implementation.
        /// </summary>
        /// <param name="myQ"></param>
        /// <param name="n"></param>
        public static void qPopulate(Queues<string> myQ, int n)
        {
            Random rnd = new Random();
            StringBuilder name = new StringBuilder();
            while (myQ.qSize() < n)
            {
                
                name.Append(names[rnd.Next(0, names.Length)]);
                name.Append(" " + names[rnd.Next(0, names.Length)]);
                myQ.qInsert(name.ToString());
                name.Clear();
            }
        }
        /// <summary>
        /// stackPopulate method in the Program class populates a Stacks instance with random names. It takes a Stacks object and an integer n as parameters. The method generates random names by combining two names from a predefined array and inserts them into the stack until it reaches the specified size n. This method is useful for testing and benchmarking the performance of the stack implementation.
        /// </summary>
        /// <param name="myStack"></param>
        /// <param name="n"></param>
        public static void stackPopulate(Stacks<string> myStack, int n)
        {
            Random rnd = new Random();
            StringBuilder name = new StringBuilder();
            while (myStack.stackSize() < n)
            {
                
                name.Append(names[rnd.Next(0, names.Length)]);
                name.Append(" " + names[rnd.Next(0, names.Length)]);
                myStack.stackInsert(name.ToString());
                name.Clear();
            }
        }
        /// <summary>
        /// StringPopulate method in the Program class populates a Strings instance with random characters. It takes a Strings object and an integer n as parameters. The method generates random characters from a predefined alphabet array and inserts them into the string until it reaches the specified length n. This method is useful for testing and benchmarking the performance of string manipulation operations.
        /// </summary>
        /// <param name="mystr"></param>
        /// <param name="n"></param>
        public static void stringPopulate(Strings mystr, int n)
        {
            Random rnd = new Random();
            while(mystr.strCount() < n)
            {
                mystr.strInsert(alphabet[rnd.Next(alphabet.Length)]);
            }

        }
    }
}
