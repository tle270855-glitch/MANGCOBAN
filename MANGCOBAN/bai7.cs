using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MANGCOBAN
{
    internal class bai7
    {
        static bool xuli(ref int[]a)
        {
            int o = a.Length - 1;
            for(int i=0; i < a.Length/2;i++) 
            {
                if (a[i] != a[o]) return true;//k doixung
                o--;
            }
            return false;//dxung
        }
        public static void Main(string[] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[] a = new int[n];
            for(int i=0;i<n;i++)
            {
                int x=int.Parse(Console.ReadLine());
                a[i]=x;
            }
            if (xuli(ref a) == false) Console.WriteLine("YES");
            else Console.WriteLine("NO");
        }
    }
}
