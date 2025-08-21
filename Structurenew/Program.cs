using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structurenew
{
    struct Employee
    {
        int eno;
        string ename;
        static string companyname;
        static Employee()
        {
            companyname = "ABC";
        }
        internal Employee(int eno, string ename)
        {
            this.eno = eno;
            this.ename = ename;
        }
        internal void Display()
        {
            Console.WriteLine("Employee number is " + eno);
            Console.WriteLine("Employee name is"+ename);
            Console.WriteLine("Company name is "+companyname);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee(111, "XYZ");
            emp.Display();

        }
    }
}
