using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGCOBAN
{
    internal class bai2
    {
        public static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[]a=new int[n];
            int kq1=0;
            double kq2=0;
            for(int i=0;i<n;i++)
            {
                int x=int.Parse(Console.ReadLine());
                a[i]=x;
                kq1 += x;
            }
            kq2 = kq1 * 1.0 / n;
            Console.WriteLine(kq1 + "\t" + kq2);   
        }
    }
}
