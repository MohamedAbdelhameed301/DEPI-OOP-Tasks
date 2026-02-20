using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D6
{
    internal interface IReportable
    {
        public List<string> CreateReport(List<Employees> list1);
    }
}
