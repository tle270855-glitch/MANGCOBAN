using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGCOBAN
{
    internal class bai3
    {
        static int lonnhat(ref int[]v)
        {
            int kq1 = 0;
            for(int i=0;i<v.Length;i++) 
            {
                if (v[i] > kq1) kq1 = v[i];
            }
            return kq1;
        }
        static int nhonhat(ref int[]v)
        {
            int kq2 = 10000;
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] < kq2) kq2 = v[i];
            }
            return kq2;

        }
        public static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[]a=new int[n];
            for(int i=0;i<n;i++)
            {
                int x=int.Parse(Console.ReadLine()) ;
                a[i]=x;
            }
            Console.WriteLine(lonnhat(ref a)+"\t"+nhonhat(ref a));
        }
    }
}
