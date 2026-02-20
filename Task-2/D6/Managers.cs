using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D6
{
    internal class Managers : Employees , IReportable ,IPrintable
    {


        // methods
        public override float CalcSalary()
        {
            return this.Salary + this.Bonus;
        }


        public List<string> CreateReport(List<Employees> l1)
        {
            int count = 0;
            // print all employees excpt Managers 
            List<string> ManagerReport = new List<string>();
            foreach (Employees emp in l1)
            {
                ++count;
                if (emp.EmpType == "Manager")
                    continue;
                else
                    ManagerReport.Add($"the {count}th {emp.EmpType} Employee salary is : {emp.CalcSalary()}\n");
            }
            return ManagerReport;
            
        }


        public void PrintData()
        {
            Console.WriteLine($"Employee Type : {this.EmpType}");
            Console.WriteLine($"{EmpType} Salary : {this.Salary}");
            Console.WriteLine($"{EmpType} Bonus: {this.Bonus}");
            Console.WriteLine($"{EmpType} Calculated Salary : {this.CalcSalary()}");
        }





    }
}
