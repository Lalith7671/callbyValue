
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace callbyValue
{
    class myclass
    {
        internal void payfee(int a)
        {
            a = a + 1500;
            Console.WriteLine("value of a is: " + a);

        }
    }
    

    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            int x = 1000;
            obj.payfee(x);
            Console.WriteLine("value of x is: " + x);
        }
    }
}
