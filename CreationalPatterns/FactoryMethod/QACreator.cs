using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.FactoryMethod
{
    public class QACreator : Creator
    {
        public override IEmployee CreateEmployee() => new QAEngineer();
    }
}
