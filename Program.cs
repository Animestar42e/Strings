using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Strings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please imput a character!");
            char mychar = Console.ReadKey().KeyChar;

            bool isLetter = char.IsLetter(mychar);
            Console.WriteLine($"\n{mychar} is a letter: {isLetter}.");

            Console.WriteLine("why do you like video games?");

            string sentence = Console.ReadLine();

            Console.WriteLine("Enter a word");

            string word = Console.ReadLine();

            bool isIn = sentence.Contains(word);

            Console.WriteLine($"{word} exists in {sentence}, {isIn}!");
        }
    }
}
