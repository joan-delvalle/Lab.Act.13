using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._13
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Please enter a name:");

            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input) && IsAlphabetic(input))
            {
                string formattedName = char.ToUpper(input[0]) + input.Substring(1).ToLower();
                Console.WriteLine("Formatted name: " + formattedName);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a non-empty alphabetic name.");
            }
        }
            static bool IsAlphabetic(string str)
            {
                foreach (char c in str)
                {
                    if (!char.IsLetter(c))
                        return false;
                }
                return true;
            }
        
    }
}
