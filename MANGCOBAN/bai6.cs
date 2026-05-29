using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGCOBAN
{
    internal class bai6
    {
        static void xuly(ref int[]a)
        {
            int g=0;
            bool u = false;
            if (a.Length % 2 != 0)
            {
                g = (a.Length / 2) + 1;
                u = true;
            }
            int j = a.Length ;
            for (int i = 0; i < a.Length/2; i++)
            {
                if (i != j)
                {
                    j--;
                    if (u == true && i == g) a[i] = a[i];
                    else
                    {
                        int tp = a[i];
                        a[i] = a[j];
                        a[j] = tp;
                    }
                   // Console.WriteLine(i + "\t" + j);
                }

            }
            foreach(int i in a) { Console.WriteLine(i); }
        }
        public static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[] a = new int[n];
            for(int i=0;i<n;i++)
            {
                int x = int.Parse(Console.ReadLine());
                a[i] = x;

            }
            xuly(ref a);
            
        }
    }
}
