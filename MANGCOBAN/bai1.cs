using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGCOBAN
{
    internal class bai1
    {
        public static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[] a=new int[n];
            for(int i=0;i<n;i++)
            {
                int x=int.Parse(Console.ReadLine()) ;
                a[i]=x;
            }
            foreach(int x in a)Console.Write(x+"\t");
        }
    }
}
