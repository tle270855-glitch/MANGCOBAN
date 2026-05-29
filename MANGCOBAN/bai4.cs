using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGCOBAN
{
    internal class bai4
    {
        public static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[] a = new int[n];
            int kq1 = 0;
            int kq2 = 0;
            for(int i=0; i<a.Length; i++) 
            {
                int x = int.Parse(Console.ReadLine());
                a[i] = x;
                if (x % 2 == 0) kq1++;
                else kq2++;
            }
            Console.Write(kq1 + "\t" + kq2);
        }
    }
}
