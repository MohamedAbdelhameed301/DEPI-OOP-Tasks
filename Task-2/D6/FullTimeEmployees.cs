using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D6
{
    internal class FullTimeEmployees : Employees ,IPrintable
    {

        #region Attributes
        public float overtime {  get; set; }

        #endregion

        #region methods
        public override float CalcSalary()
        {
            return overtime + this.Salary;
        }

        public void PrintData()
        {
            Console.WriteLine($"Employee Type : {this.EmpType}");
            Console.WriteLine($"{EmpType} Salary : {this.Salary}");
            Console.WriteLine($"{EmpType} Bounas : {this.Bonus}");
            Console.WriteLine($"{EmpType} Overtime : {this.overtime}");
            Console.WriteLine($"{EmpType} Calculated Salary : {this.CalcSalary()}");
        }

        #endregion

 


    }
}
