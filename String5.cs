using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace M1M1
{
    public class String5
    {
        public static void Main(string[] args)
        {

            Console.WriteLine("Enter a sentecne");
            string sentence = Console.ReadLine();


            string pattern = @"^[A-Za-z ]+$";
            bool isMatch = Regex.IsMatch(sentence, pattern);
            if (isMatch)
            {
                Console.WriteLine("Valid Sentence");
                string[] words = sentence.Split(' ');
                Console.WriteLine("Word Count : " + words.Length);
                //int i = 0;
                //char[] word = words[i].ToCharArray();


                int vCount = 0;


                for (int i = 0; i < sentence.Length; i++)
                {
                    char ch = char.ToLower(sentence[i]);
                    if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
                    {
                        vCount++;
                    }

                }
                Console.WriteLine("Vowel Count :" + vCount);

                Console.WriteLine("UpperCase sentence :" + sentence.ToUpper());

                string longestWord = words[0];
                for (int i = 1; i < words.Length; i++)
                {
                    if (words[i].Length > longestWord.Length)
                    {
                        longestWord = words[i];
                    }
                }
                Console.WriteLine("Longest Word :" + longestWord);

            }

            else
            {
                Console.WriteLine("Invalid Sentence");
            }
        }
    }
}
