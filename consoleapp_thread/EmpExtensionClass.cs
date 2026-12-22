using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace consoleapp_thread
{
    internal static class EmpExtensionClass
    {
        internal static void DisplayEmpDetails(this Employee emp)
        { 
             Console.WriteLine($"Employee Name: {emp.name}, Employee Salary: {emp.salary}");

        }


        internal static bool IsHigherEarner(this Employee emp , double threshold)
        {
            return emp.salary > threshold;
                
           
        }
    }
}
