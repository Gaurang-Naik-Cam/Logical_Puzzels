using System;
using System.Collections.Generic;
using System.Text;

namespace Logical_Puzzels
{
    internal static class LogicalMethods
    {
        /// <summary>
        /// Reverses any string using String or Stringbuilder
        /// </summary>
        /// <param name="input">ifornput  reversing the text</param>
        internal static void ReverseString(string input)
        {
            Console.WriteLine("-------Reversing the String-------");
            //string output = string.Empty;
            StringBuilder sb = new StringBuilder();
            for(int i= input.Length-1;i >= 0; i--)
            {
                //output += input[i];
                sb.Append(input[i]);
            }
            Console.WriteLine(sb.ToString());
            Console.WriteLine("----------------------");
        }

        /// <summary>
        /// Reverses any string using Two pointer method to achieve better performance
        /// </summary>
        /// <param name="input">ifornput  reversing the text</param>
        internal static void ReverseStringTP(string input)
        {
            Console.WriteLine("-------Reversing the String-------");
            char[] charArrayInput = input.ToCharArray();
            int startIndex = 0; int endIndex = charArrayInput.Length - 1;
            while (startIndex < endIndex)
            {               
                Console.WriteLine($"CharArray[{startIndex}] = {charArrayInput[endIndex]}");
                charArrayInput[startIndex] = charArrayInput[endIndex];
                startIndex++;
                endIndex--;
            }
            Console.WriteLine(new String(charArrayInput));
            Console.WriteLine("----------------------");
        }
    }
}
