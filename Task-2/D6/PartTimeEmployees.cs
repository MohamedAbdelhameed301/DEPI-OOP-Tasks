using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D6
{
    internal class PartTimeEmployees : Employees , IPrintable
    {
        //attributes
        public float hourRate {  get; set; }
        public float hours {  get; set; }


        // methods
        public override float CalcSalary()
        {
            return hourRate*hours;
        }

        public void PrintData()
        {
            Console.WriteLine($"Employee Type : {this.EmpType}");
            Console.WriteLine($"{EmpType} Hour Rate : {this.hourRate}");
            Console.WriteLine($"{EmpType} Working Hours : {this.hours}");
            Console.WriteLine($"{EmpType} Bonus : {this.Bonus}");
            Console.WriteLine($"{EmpType} Calculated Salary : {this.CalcSalary()}");
        }



    }
}
