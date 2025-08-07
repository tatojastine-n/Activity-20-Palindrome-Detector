using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Palindrome_Detector
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = new string[5];

            Console.WriteLine("Enter 5 words to check for palindrome:");

            for (int i = 0; i < words.Length; i++)
            {
                Console.Write($"Word {i + 1}: ");
                words[i] = Console.ReadLine().ToLower(); // Convert to lowercase for case-insensitive comparison
            }
            
            Console.WriteLine("\nPalindrome Check Results:");

            foreach (string word in words)
            {
                bool isPalindrome = true;
                int left = 0;
                int right = word.Length - 1;

                // Check each character pair
                while (left < right)
                {
                    if (word[left] != word[right])
                    {
                        isPalindrome = false;
                        break;
                    }
                    left++;
                    right--;
                }

                Console.WriteLine($"{word}: {(isPalindrome ? "Palindrome" : "Not a Palindrome")}");
            }
        }
    }
}
