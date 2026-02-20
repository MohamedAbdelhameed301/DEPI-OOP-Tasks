using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D6
{
    internal abstract class Employees
    {
        #region Attributies
        public float Salary { set; get; }
        public float Bonus { set; get; }
        public string EmpType { set; get; }

        #endregion

        #region Methods
        public abstract float CalcSalary();
        #endregion

        #region Constructors


        #endregion

    }
}
