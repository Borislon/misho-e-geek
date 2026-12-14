using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _26._12._14mishoegeek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] array = new string[] { "m", "i", "s", "h", "o", " ", "e", " ", "g", "e", "e", "k", ".", " "};
            while(true)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    Console.ReadKey(true);
                    Console.Write(array[i]);
                }
            }
        }
    }
}
