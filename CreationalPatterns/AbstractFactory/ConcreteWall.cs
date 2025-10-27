using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.AbstractFactory
{
    internal class ConcreteWall: IWall
    {
        public string AddPart() => "There is now another rod in the wall";
    }
}
