using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace consoleapp_thread
{
    internal class ThreadExample
    {
        static object obj = new object();
      
        internal static void ThreadM1 ()

        {
            lock(obj)
             {
                for (int i = 0; i < 6; i++)
                {
                    Console.WriteLine(i);
                    Thread.Sleep(1000);
                }
            }
        }
        internal static void ThredM2()
        {
            lock(obj)
            {
                for (int i = 6; i >= 1; i--)
                {
                    Console.WriteLine(i);
                    Thread.Sleep(1000);
                }
            }
        }
    }
}
