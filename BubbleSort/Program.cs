using System;
using System.Collections.Generic;

namespace BubbleSort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 5, 3, 8, 1, 2 };

            numbers = BubbleSort(numbers);

            Console.WriteLine("Sorted List:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
        }

        public static List<int> BubbleSort(List<int> numbers)
        {
            bool isSwap;

            do
            {
                isSwap = false; 

                for (int i = 0; i < numbers.Count - 1; i++)
                {
                    if (numbers[i] > numbers[i + 1])
                    {
                       int temp = numbers[i];
                        numbers[i] = numbers[i + 1];
                        numbers[i + 1] = temp;

                        isSwap = true; 
                    }
                }
            } while (isSwap); 

            return numbers;
        }
    }
}

