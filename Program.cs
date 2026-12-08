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
            dicPopulate(myDic,N);
            hashPopulate(myHash,N);
            arrayPopulate(myArr, N);
            linkedListPopulate(myLinkedList, N);
            listPopulate(myList, N);
            qPopulate(myQ, N);
            stackPopulate(myStack, N);
            stringPopulate(myStr, N);
            Console.WriteLine("Done populating!!");
            Console.WriteLine("\nArray\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myArr.arrayInsert, rnd.Next(N-1), rnd.Next(N - 1))); 
            Console.WriteLine("Access ticks: "+bnch.timeMe(myArr.arrayAccess, rnd.Next(N-1)).time);
            Console.WriteLine("Deletion ticks: "+ bnch.timeMe(myArr.arrayDelete, rnd.Next(N - 1)));
            var arraySearchResult = bnch.timeMe(myArr.arraySearch, rnd.Next(N - 1));
            Console.WriteLine("Search ticks: " + arraySearchResult.time + " Result: " + arraySearchResult.value);
            var arrayTraversalResult = bnch.timeMe(myArr.arrayTraversal);
            Console.WriteLine("Traversal ticks: "+ arrayTraversalResult.time+" Operations: "+arrayTraversalResult.value);
            Console.WriteLine("Sort ticks: " + bnch.timeMe(myArr.arraySort));

            Console.WriteLine("\nList\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myList.listInsert, names[rnd.Next(names.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myList.listAccess, rnd.Next(N - 1)));
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myList.listRemove, names[rnd.Next(names.Length)]));
            var listSearchResult = bnch.timeMe(myList.listSearch, names[rnd.Next(names.Length)]);
            Console.WriteLine("Search ticks: " + listSearchResult.time + " Result: " + listSearchResult.value);
            var listTraversalResult = bnch.timeMe(myList.listTraversal);
            Console.WriteLine("Traversal ticks: " + listTraversalResult.time + " Operations: " + listTraversalResult.value);
            Console.WriteLine("Sort ticks: " + bnch.timeMe(myList.listSort));

            Console.WriteLine("\nStack\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myStack.stackInsert, names[rnd.Next(names.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myStack.stackAccess).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myStack.stackRemove));   
            var stackSearchResult = bnch.timeMe(myStack.stackSearch, names[rnd.Next(names.Length)]);
            Console.WriteLine("Search ticks: " + stackSearchResult.time + " Result: " + stackSearchResult.value);
            myStack.stackCopy();
            var stackTraversalResult = bnch.timeMe(myStack.stackTraversal);
            Console.WriteLine("Traversal ticks: " + stackTraversalResult.time + " Operations: " + stackTraversalResult.value);

            Console.WriteLine("\nQueue\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myQ.qInsert, names[rnd.Next(names.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myQ.qAccess).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myQ.qDelete));
            var queueSearchResult = bnch.timeMe(myQ.qSearch, names[rnd.Next(names.Length)]);
            Console.WriteLine("Search ticks: " + queueSearchResult.time + " Result: " + queueSearchResult.value);
            var queueTraversalResult = bnch.timeMe(myQ.qTraversal);
            Console.WriteLine("Traversal ticks: " + queueTraversalResult.time + " Operations: " + queueTraversalResult.value);

            Console.WriteLine("\nString\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myStr.strInsert, alphabet[rnd.Next(alphabet.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myStr.strAccess, rnd.Next(N - 1)).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myStr.strRemove, rnd.Next(N - 1)));
            var stringSearchResult = bnch.timeMe(myStr.strSearch, alphabet[rnd.Next(alphabet.Length)]);
            Console.WriteLine("Search ticks: " + stringSearchResult.time + " Result: " + stringSearchResult.value);
            var stringTraversalResult = bnch.timeMe(myStr.strTraversal);
            Console.WriteLine("Traversal ticks: " + stringTraversalResult.time + " Operations: " + stringTraversalResult.value);
            Console.WriteLine("Sort ticks: " + bnch.timeMe(myStr.strSort));

            Console.WriteLine("\nLinked List\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myLinkedList.linkedListInsert, rnd.Next()));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myLinkedList.linkedListAccess).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myLinkedList.linkedListRemove, rnd.Next(N - 1)));
            var linkedListSearchResult = bnch.timeMe(myLinkedList.linkedListSearch, rnd.Next(N-1));
            Console.WriteLine("Search ticks: " + linkedListSearchResult.time + " Result: " + linkedListSearchResult.value);
            var linkedListTraversalResult = bnch.timeMe(myLinkedList.linkedListTraversal);
            Console.WriteLine("Traversal ticks: " + linkedListTraversalResult.time + " Operations: " + linkedListTraversalResult.value);
            Console.WriteLine("Sort Ticks: " + bnch.timeMe(myLinkedList.linkedListSort));

            Console.WriteLine("\nDictionary\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myDic.dicInsert, rnd.Next(N), names[rnd.Next(names.Length)]));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myDic.dicAccess, rnd.Next(N - 1)).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myDic.dicRemove, rnd.Next(N - 1)));
            var dicSearchResult = bnch.timeMe(myDic.dicSearch, rnd.Next(N - 1));
            Console.WriteLine("Search ticks: " + dicSearchResult.time + " Result: " + dicSearchResult.value);
            var dicTraversalResult = bnch.timeMe(myDic.dicTraveral);
            Console.WriteLine("Traversal ticks: " + dicTraversalResult.time + " Operations: " + dicTraversalResult.value);
            Console.WriteLine("Sort ticks: " + bnch.timeMe(myDic.dicSort));

            Console.WriteLine("\nPriority Queue\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myPrioQ.prioQInsert, names[rnd.Next(names.Length)], rnd.Next(1, 4)));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myPrioQ.prioQAccess).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myPrioQ.prioQRemove));
            var prioQSearchResult = bnch.timeMe(myPrioQ.prioQSearch, names[rnd.Next(names.Length)]);
            Console.WriteLine("Search ticks: " + prioQSearchResult.time + " Result: " + prioQSearchResult.value);
            var prioQTraversalResult = bnch.timeMe(myPrioQ.prioQTraversal);
            Console.WriteLine("Traversal ticks: " + prioQTraversalResult.time + " Operations: " + prioQTraversalResult.value);

            Console.WriteLine("\nHashSet\n");
            Console.WriteLine("Insertion ticks: " + bnch.timeMe(myHash.hashInsert, rnd.Next(N - 1)));
            Console.WriteLine("Access ticks: " + bnch.timeMe(myHash.hashAccess, rnd.Next(N - 1)).time);
            Console.WriteLine("Deletion ticks: " + bnch.timeMe(myHash.hashRemove, rnd.Next(N - 1)));
            var hashSearchResult = bnch.timeMe(myHash.hashSearch, rnd.Next(N - 1));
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

        public static void hashPopulate(HashSets<int> myHash, int n)
        {
            Random rnd = new Random();
            while(myHash.hashCount() < n)
            {
                myHash.hashInsert(rnd.Next(0,n+n));
            }
        }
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
        public static void linkedListPopulate(LinkedLists<int> linked, int n)
        {
            Random rnd = new Random();
            while(linked.linkedListSize() < n)
            {
                linked.linkedListInsert(rnd.Next());
            }
            
        }
        public static void arrayPopulate(Arrays<int> arr, int n)
        {
            Random rnd = new Random();
            int i = 0;
            while(arr.arraySize() < n)
            {
                arr.arrayInsert(rnd.Next(), i);
                    i++;
            }
        }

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
