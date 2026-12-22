using static consoleapp_thread.DelegateClass;

namespace consoleapp_thread
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee { name = "John", salary = 50000 };
            emp1.DisplayEmpDetails();
            bool isHigherEarner = emp1.IsHigherEarner(45000);
            Console.WriteLine($"Is {emp1.name} a higher earner? {isHigherEarner}");


            DelegateClass delegateClass = new DelegateClass();
            //  MyDelegate del = new MyDelegate(delegateClass.SingleMethod);
            MulticastDel del = new MulticastDel(delegateClass.SingleMethod);

            del += delegateClass.SecondMethod;
            del += delegateClass.ThirdMethod;
            del(30,40);
           
            // ThreadExample th = new ThreadExample();
            // Thread t1 = new Thread(ThreadExample.ThreadM1);
            // t1.Name = "thread1";
            // t1.Start();
            //// t1.Join();
            // Thread t2 = new Thread(ThreadExample.ThreadM1);
            // t2.Name = "thread2";
            // t2.Start();
            // 
            //Cricket cricket = new Cricket();

            //Console.WriteLine("Cricket match started:");
            //         Thread t1 = new Thread(() => Cricket.PlayInnigs("player A",true));
            //         Thread t2 = new Thread(() => Cricket.PlayInnigs("player B",false));
            //         t1.Start();
            //         t2.Start();

            //         t1.Join();
            //         t2.Join();


            //         Console.WriteLine("\nMatch Result:");

            //         Console.WriteLine($"Player A: {Cricket.PlayerARuns}");
            //         Console.WriteLine($"Player B: {Cricket.PlayerBRuns}");

            //         if (Cricket.PlayerARuns > Cricket.PlayerBRuns)
            //             Console.WriteLine("Player A Wins!");
            //         else if (Cricket.PlayerARuns < Cricket.PlayerBRuns)
            //             Console.WriteLine("Player B Wins!");
            //         else
            //             Console.WriteLine("Match Draw!");
        }
    }
}
