using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.FactoryMethod
{
    public class QAEngineer : IEmployee
    {
        public string MakeExcuse() => "Must be not my problem";
    }
}
