using EmployeeData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Public_accessmodifiers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employeedetailsclasslibrary emp =new Employeedetailsclasslibrary();
            Console.WriteLine("employee id is :"+emp.id);
            Console.WriteLine("employee name is :"+emp.name);
            Console.WriteLine("employee age is" + emp.age);
            Console.WriteLine("employee salry is:"+emp.salary);
            emp.Display();
        }
    }
}
