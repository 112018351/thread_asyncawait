using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace consoleapp_thread
{
    internal class Cricket
    {
       internal static int PlayerARuns = 0;
       internal static int PlayerBRuns = 0;
        internal static object obj = new object();
        internal static void PlayInnigs(string player,bool isPlayerA)
        {
            
            Random random = new Random(Guid.NewGuid().GetHashCode());
            int totalRuns = 0;

        
          
            


                for (int ball = 1; ball <= 6; ball++)
                {
                    int runs = random.Next(0, 7);
                    totalRuns += runs;

                    Console.WriteLine(
                    $"{player} - Ball {ball}: {runs} Runs");

                    Thread.Sleep(500);
                }
            lock (obj)
            {
                if (isPlayerA)
                    PlayerARuns = totalRuns;
                else
                    PlayerBRuns = totalRuns;

                Console.WriteLine(
                    $"{player} Total Score: {totalRuns}");
            }


          
            
        }
    }
 }

