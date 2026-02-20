namespace D6
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region list of Employees & print each salary
            
            FullTimeEmployees femp1 = new FullTimeEmployees();
            femp1.Salary = 1000;   
            femp1.overtime = 2000;
            femp1.EmpType = "Full Time";
            /////////////OBJ 2///////////////
            FullTimeEmployees femp2 = new FullTimeEmployees();
            femp2.Salary = 3000;
            femp2.overtime = 1000;
            femp2.EmpType = "Full Time";
            /////////////OBJ 3///////////////
            PartTimeEmployees pemp1 = new PartTimeEmployees();
            pemp1.hourRate = 1000;
            pemp1.hours = 5;
            pemp1.EmpType = "Part Time";
            /////////////OBJ 4////////
            Managers mang1 = new Managers();
            mang1.Salary = 6000;
            mang1.Bonus = 0;
            mang1.EmpType = "Manager";
            /////////////OBJ 5////////
            Managers mang2 = new Managers();
            mang2.Salary = 6000;
            mang2.Bonus = 2000;
            mang2.EmpType = "Manager";
            /////////////OBJ 6////////
            HRs hr1 = new HRs();
            hr1.Salary = 5000;
            hr1.Bonus = 500;
            hr1.EmpType = "HR";
            ///////////////// Add Objs to List //////////////////////
            List<Employees> emps = new List<Employees>();
            emps.Add(femp1);
            emps.Add(femp2);
            emps.Add(pemp1);
            emps.Add(mang1);
            emps.Add(mang2);
            emps.Add(hr1);
            //////////Loop on the list and print each emp salary//////////
            


            //int count = 0;
            //foreach (Employees emp in emps)
            //{
            //    ++count;
            //    Console.WriteLine($"the {count}th {emp.EmpType} Employee salary is : {emp.CalcSalary()}");
            //}



            #endregion

            #region List of Reports


            List<List<string>> Reports = new List<List<string>>();
            Reports.Add(hr1.CreateReport(emps));
            Reports.Add(mang1.CreateReport(emps));
            bool flag = true;
            Console.WriteLine("------------- HR Report ---------------\n");
            for (int i = 0; i < Reports.Count; i++)
            {
                for (int j = 0; j < Reports[i].Count; j++)
                {
                    Console.WriteLine(Reports[i][j]);
                }
                if (flag)
                {
                    Console.WriteLine("------------- Manager Report ---------------\n");
                    flag = false;
                }

            }


            #endregion

            #region Print All Employee Data

            //PrintAll(mang1);

            #endregion

        }

        public static void PrintAll(IPrintable obj)
        {
            obj.PrintData();
        }

    }
}
