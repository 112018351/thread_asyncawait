using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace consoleapp_thread
{
    internal class DelegateClass
    {
        // single casst and multi cast delegate
       // public delegate void MyDelegate(string message);

        public delegate void MulticastDel(int x, int y);

        internal  void SingleMethod(int x, int y)
        {
            Console.WriteLine($"addition is:{x + y}");
           
        }

        internal void SecondMethod(int x,int y)
        {
            Console.WriteLine($"subtraction is:{x - y}");
        }
        internal void  ThirdMethod(int x,int y)
        {
            Console.WriteLine($"multiplication is:{x * y}");
        }
    }
}
