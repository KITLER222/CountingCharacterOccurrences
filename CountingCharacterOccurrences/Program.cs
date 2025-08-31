using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountingCharacterOccurrences
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите строку");
            string line = Console.ReadLine();

            Console.WriteLine("Введите символ для подсчёта");
            char symbol = char.Parse(Console.ReadLine());

            int enteredWord = CountChar(line, symbol);
            Console.WriteLine(enteredWord);
        }

        public static int CountChar(string s, char ch)
        {
            int count = 0;
            for (int i = 0; i < s.Length; i++) 
            {
                if (s[i] == ch)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
