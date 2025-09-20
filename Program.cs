using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab88
{
    internal class Program
    {
        static int Search(int[] arr, int target)
        {
            int count = 0;
            int low = 0;
            int high = arr.Length - 1;
            int mid = low + (high - low) / 2;

            while (high >= low)
            {
                count++;
                if (arr[mid] == target)
                {
                    Console.WriteLine($"mid={mid} , high= {high} , low= {low}");
                    Console.WriteLine($"the count is {count}");
                    return mid;
                }
                else if (arr[mid] > target)
                {
                    high = mid - 1;
                    mid = low + (high - low) / 2;
                }
                else if (arr[mid] < target)
                {
                    low = mid + 1;
                    mid = low + (high - low) / 2;
                }
                Console.WriteLine($"mid={mid} , high= {high} , low= {low}");
                Console.WriteLine($"the count is {count}");

            }
            return -1;
        }
        static void Main(string[] args)
        {
            int[] arr = { 2, 5, 8, 12, 16, 23, 38, 56, 72, 91 };
            Console.WriteLine(Search(arr, 23));
        }
    }
}
