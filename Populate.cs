using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProjectDataStructure
{
    public class Populate
    {
        public void dicPopulate(int z)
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
