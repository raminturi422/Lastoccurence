using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lastoccurence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of the array:");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine("Enter the element:");
            for(int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Enter the element to find the last occurrence:");
            int l = int.Parse(Console.ReadLine());
            int lastIndex = -1;
            for (int i = 0; i < n; i++)
            {
                if (arr[i] == l)
                {
                    lastIndex = i;
                }
            }
            Console.WriteLine("last occurence: " + lastIndex);

        }
    }
}
