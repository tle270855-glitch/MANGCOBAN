using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGCOBAN
{
    internal class bai5
    {
        public static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int x=int.Parse(Console.ReadLine());
            int[] a = new int[n];
            for(int i=0;i<n;i++)
            {
                int x0=int.Parse(Console.ReadLine());
                a[i] = x0;
            }
            bool u = false;
            for(int i=0;i<n;i++)
            {
                if (a[i]==x)
                {
                    Console.WriteLine(i);
                    u = true;
                    break;
                }
               
            }
            if (u == false) Console.WriteLine(-1);
        }
    }
}
