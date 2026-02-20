using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D6
{
    internal class HRs : Employees , IReportable , IPrintable
    {

        // methods
        public override float CalcSalary()
        {
            return this.Salary + this.Bonus;
        }

        public List<string> CreateReport(List<Employees> l1)
        {
            
            int count = 0;
            // print all employees excpt Managers and HRs
            List<string> HrReport = new List<string>();
            foreach (Employees emp in l1) {
                ++count;
                if(emp.EmpType=="Manager" || emp.EmpType == "HR")
                    continue;
                else
                    HrReport.Add($"the {count}th {emp.EmpType} Employee salary is : {emp.CalcSalary()} \n") ;
            }
            return HrReport;
        }


        public void PrintData()
        {
            Console.WriteLine($"Employee Type : {this.EmpType}");
            Console.WriteLine($"{EmpType} Salary : {this.Salary}");
            Console.WriteLine($"{EmpType} Bonus : {this.Bonus}");
            Console.WriteLine($"{EmpType} Calculated Salary : {this.CalcSalary()}");
        }



    }
}
