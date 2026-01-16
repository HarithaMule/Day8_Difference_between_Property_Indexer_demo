using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diff_Property_Indexer_demo
{
    internal class Program
    {
        class Employee
        {
            //creating property for employee id , name
            public int EmployeeId { get; set; }
            public string Name { get; set; }
            //creating indexer for attendance
        
            private int[] Attendance = new int[5];
            //indexer to access attendance using index 
            public int this[int index]
            {
                get { return Attendance[index]; }
                set { Attendance[index] = value; }
            }
        }
        static void Main(string[] args)
        {
            //creating object of employee class
            Employee emp = new Employee();
            //assigning values for property
            emp.EmployeeId = 1;
            emp.Name = "Haritha";
            //assigning values for indexer
            emp[0] = 1;//1 for present , 0 for absent 
            emp[1] = 1;
            emp[2] = 1;
            emp[3] = 0;
            Console.WriteLine("Printing employee name using property :" + emp.Name);
            Console.WriteLine("Printing attendance using indexer:");
            Console.WriteLine("Day1:" + emp[0]);
            Console.WriteLine("Day1:" + emp[1]);
            Console.WriteLine("Day1:" + emp[2]);
            Console.WriteLine("Day1:" + emp[3]);


        }
    }
}
